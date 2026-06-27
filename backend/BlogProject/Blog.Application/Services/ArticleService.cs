using AutoMapper;
using Blog.Application.Services.Interfaces;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Domain.ValueObjects;
using Blog.Infrastructure.Hubs;
using Blog.Infrastructure.Services.Interfaces;
using Blog.Shared.Constants;
using Blog.Shared.DTOs;
using Blog.Shared.Requests;
using Blog.Shared.Responses;

namespace Blog.Application.Services;

/// <summary>
/// 文章服务 - 核心业务逻辑
/// 负责文章的增删改查、搜索、归档、前后篇导航、点赞、回收站管理
/// 写操作后自动清除 Redis 缓存，并通过 SignalR 推送通知
/// </summary>
public class ArticleService : IArticleService
{
    private readonly IArticleRepository _articleRepo;
    private readonly ICategoryRepository _categoryRepo;
    private readonly ITagRepository _tagRepo;
    private readonly IMarkdownService _markdown;
    private readonly IRedisCacheService _cache;
    private readonly IHubNotificationService _hub;
    private readonly IMapper _mapper;

    public ArticleService(
        IArticleRepository articleRepo, ICategoryRepository categoryRepo,
        ITagRepository tagRepo, IMarkdownService markdown,
        IRedisCacheService cache, IHubNotificationService hub, IMapper mapper)
    {
        _articleRepo = articleRepo; _categoryRepo = categoryRepo;
        _tagRepo = tagRepo; _markdown = markdown;
        _cache = cache; _hub = hub; _mapper = mapper;
    }

    /// <summary>根据 ID 获取文章详情（公开访问，增加浏览量）</summary>
    public async Task<ArticleDto?> GetByIdAsync(string id)
    {
        var article = await _articleRepo.GetByIdAsync(id);
        if (article == null) return null;
        article.IncrementViews();
        await _articleRepo.UpdateAsync(id, article);
        return await EnrichDto(article);
    }

    /// <summary>管理员获取文章（不增加浏览量）</summary>
    public async Task<ArticleDto?> GetByIdAdminAsync(string id)
    {
        var article = await _articleRepo.GetByIdAdminAsync(id);
        return article == null ? null : await EnrichDto(article);
    }

    /// <summary>根据 URL Slug 获取文章详情</summary>
    public async Task<ArticleDto?> GetBySlugAsync(string slug)
    {
        var article = await _articleRepo.GetBySlugAsync(slug);
        return article == null ? null : await EnrichDto(article);
    }

    /// <summary>获取文章列表（支持多条件筛选 + 分页 + 排序）</summary>
    public async Task<PagedResult<ArticleListDto>> GetListAsync(ArticleQueryRequest request)
    {
        var (articles, total) = await _articleRepo.GetListAsync(
            request.CategoryId, request.TagId, request.Search, request.Sort,
            request.Pinned, request.Featured, request.ExcludePinned, request.Page, request.PageSize);
        var dtos = new List<ArticleListDto>();
        foreach (var a in articles) { var d = _mapper.Map<ArticleListDto>(a); await EnrichListDto(d, a); dtos.Add(d); }
        return PagedResult<ArticleListDto>.From(dtos, total, request.Page, request.PageSize);
    }

    /// <summary>获取上一篇文章</summary>
    public async Task<ArticleDto?> GetPrevAsync(string id)
    { var a = await _articleRepo.GetPrevAsync(id); return a == null ? null : await EnrichDto(a); }

    /// <summary>获取下一篇文章</summary>
    public async Task<ArticleDto?> GetNextAsync(string id)
    { var a = await _articleRepo.GetNextAsync(id); return a == null ? null : await EnrichDto(a); }

    /// <summary>获取相关推荐文章（同分类或同标签，排除自身）</summary>
    public async Task<List<ArticleListDto>> GetRelatedAsync(string id, int limit = 4)
    {
        var articles = await _articleRepo.GetRelatedAsync(id, limit);
        var dtos = new List<ArticleListDto>();
        foreach (var a in articles) { var d = _mapper.Map<ArticleListDto>(a); await EnrichListDto(d, a); dtos.Add(d); }
        return dtos;
    }

    /// <summary>获取文章归档（按年-月分组统计）</summary>
    public async Task<List<ArchiveDto>> GetArchiveAsync()
    {
        var articles = await _articleRepo.GetArchiveAsync();
        return articles.GroupBy(a => a.CreatedAt.Year).Select(g => new ArchiveDto
        {
            Year = g.Key,
            Months = g.GroupBy(a => a.CreatedAt.Month).Select(m => new ArchiveMonthDto
            {
                Month = m.Key,
                Articles = m.Select(a => new ArticleListDto { Id = a.Id, Title = a.Title, Slug = a.Slug, CreatedAt = a.CreatedAt, Views = a.Views, CommentsCount = a.CommentsCount }).ToList()
            }).OrderByDescending(m => m.Month).ToList()
        }).OrderByDescending(a => a.Year).ToList();
    }

    /// <summary>
    /// 创建新文章
    /// 流程：Markdown→HTML → 生成摘要 → 创建实体 → 入库 → 更新分类/标签计数 → 清缓存 → 推送通知
    /// </summary>
    public async Task<ArticleDto> CreateAsync(CreateArticleRequest request, string authorName)
    {
        var isHtml = request.Content.TrimStart().StartsWith('<');
        var html = isHtml ? request.Content : _markdown.ToHtml(request.Content);
        var excerpt = string.IsNullOrEmpty(request.Excerpt)
            ? (isHtml ? request.Content.Replace("<", "").Replace(">", "")[..Math.Min(200, request.Content.Length)] : _markdown.ExtractExcerpt(request.Content))
            : request.Excerpt;
        var author = new AuthorInfo(authorName);

        // 领域工厂方法创建文章
        // 全局唯一置顶：新文章置顶时先取消所有旧置顶
        if (request.IsPinned) await _articleRepo.UnpinAllAsync();

        var article = Article.Create(request.Title, request.Content, html, excerpt,
            request.CategoryId, request.TagIds, author, request.Cover,
            request.IsPinned, request.IsFeatured, request.IsPublished, request.Keywords);
        await _articleRepo.CreateAsync(article);

        // 更新分类计数
        var cat = await _categoryRepo.GetByIdAsync(request.CategoryId);
        if (cat != null) { cat.IncrementArticleCount(); await _categoryRepo.UpdateAsync(cat.Id, cat); }

        // 更新标签计数
        foreach (var tid in request.TagIds)
        { var t = await _tagRepo.GetByIdAsync(tid); if (t != null) { t.IncrementArticleCount(); await _tagRepo.UpdateAsync(t.Id, t); } }

        await _cache.RemoveByPatternAsync("articles");
        await _cache.RemoveAsync(AppConstants.RedisKeys.CategoryCache);
        await _cache.RemoveAsync(AppConstants.RedisKeys.TagCache);
        var dto = await EnrichDto(article);
        await _hub.NotifyNewArticleAsync(_mapper.Map<ArticleListDto>(dto)); // 实时推送
        return dto;
    }

    /// <summary>更新文章信息</summary>
    public async Task<ArticleDto> UpdateAsync(string id, UpdateArticleRequest request)
    {
        var article = await _articleRepo.GetByIdAsync(id) ?? throw new KeyNotFoundException($"文章 {id} 不存在");

        if (request.IsPinned) await _articleRepo.UnpinAllAsync(id);

        var isHtml = request.Content.TrimStart().StartsWith('<');
        var htmlContent = isHtml ? request.Content : _markdown.ToHtml(request.Content);
        article.Update(request.Title, request.Content, htmlContent, request.Excerpt,
            request.CategoryId, request.TagIds, request.Cover,
            request.IsPinned, request.IsFeatured, request.IsPublished, request.Keywords);
        await _articleRepo.UpdateAsync(id, article);
        await _cache.RemoveByPatternAsync("articles");
        await _cache.RemoveAsync(AppConstants.RedisKeys.CategoryCache);
        await _cache.RemoveAsync(AppConstants.RedisKeys.TagCache);
        return await EnrichDto(article);
    }

    /// <summary>软删除 - 移入回收站，同步扣减分类/标签计数</summary>
    public async Task SoftDeleteAsync(string id)
    {
        var article = await _articleRepo.GetByIdAdminAsync(id) ?? throw new KeyNotFoundException("文章不存在");
        article.SoftDelete();
        await _articleRepo.UpdateAsync(id, article);
        // 扣减分类和标签计数
        var cat = await _categoryRepo.GetByIdAsync(article.CategoryId);
        if (cat != null) { cat.DecrementArticleCount(); await _categoryRepo.UpdateAsync(cat.Id, cat); }
        foreach (var tid in article.TagIds)
        { var t = await _tagRepo.GetByIdAsync(tid); if (t != null) { t.DecrementArticleCount(); await _tagRepo.UpdateAsync(t.Id, t); } }
        await _cache.RemoveByPatternAsync("articles");
        await _cache.RemoveAsync(AppConstants.RedisKeys.CategoryCache);
        await _cache.RemoveAsync(AppConstants.RedisKeys.TagCache);
        await _cache.RemoveAsync(Blog.Shared.Constants.AppConstants.RedisKeys.CategoryCache);
        await _cache.RemoveAsync(Blog.Shared.Constants.AppConstants.RedisKeys.TagCache);
    }

    /// <summary>从回收站恢复，同步恢复分类/标签计数</summary>
    public async Task RestoreAsync(string id)
    {
        var article = await _articleRepo.GetByIdAdminAsync(id) ?? throw new KeyNotFoundException("文章不存在");
        article.Restore();
        await _articleRepo.UpdateAsync(id, article);
        // 恢复分类和标签计数
        var cat = await _categoryRepo.GetByIdAsync(article.CategoryId);
        if (cat != null) { cat.IncrementArticleCount(); await _categoryRepo.UpdateAsync(cat.Id, cat); }
        foreach (var tid in article.TagIds)
        { var t = await _tagRepo.GetByIdAsync(tid); if (t != null) { t.IncrementArticleCount(); await _tagRepo.UpdateAsync(t.Id, t); } }
        await _cache.RemoveByPatternAsync("articles");
        await _cache.RemoveAsync(AppConstants.RedisKeys.CategoryCache);
        await _cache.RemoveAsync(AppConstants.RedisKeys.TagCache);
        await _cache.RemoveAsync(Blog.Shared.Constants.AppConstants.RedisKeys.CategoryCache);
        await _cache.RemoveAsync(Blog.Shared.Constants.AppConstants.RedisKeys.TagCache);
    }

    /// <summary>文章点赞</summary>
    public async Task LikeAsync(string id)
        => await _articleRepo.IncrementLikesAsync(id); 

    /// <summary>永久删除 - 从数据库物理删除，不可恢复</summary>
    public async Task PermanentDeleteAsync(string id)
    { await _articleRepo.PermanentDeleteAsync(id); await _cache.RemoveByPatternAsync("articles"); }

    /// <summary>获取回收站文章列表（仅管理员）</summary>
    public async Task<PagedResult<ArticleListDto>> GetTrashAsync(int page = 1, int pageSize = 10)
    {
        var (articles, total) = await _articleRepo.GetTrashAsync(page, pageSize);
        return PagedResult<ArticleListDto>.From(_mapper.Map<List<ArticleListDto>>(articles), total, page, pageSize);
    }

    /// <summary>填充文章 DTO（分类名 + 标签名）</summary>
    private async Task<ArticleDto> EnrichDto(Article a)
    {
        var dto = _mapper.Map<ArticleDto>(a);
        if (!string.IsNullOrEmpty(a.CategoryId)) { var c = await _categoryRepo.GetByIdAsync(a.CategoryId); dto.CategoryName = c?.Name ?? "未分类"; }
        dto.TagNames = (await Task.WhenAll(a.TagIds.Select(async tid => (await _tagRepo.GetByIdAsync(tid))?.Name ?? ""))).Where(n => !string.IsNullOrEmpty(n)).ToList()!;
        dto.ContentHtml = a.ContentHtml;
        return dto;
    }

    /// <summary>填充文章列表 DTO</summary>
    private async Task EnrichListDto(ArticleListDto dto, Article a)
    {
        if (!string.IsNullOrEmpty(a.CategoryId)) { var c = await _categoryRepo.GetByIdAsync(a.CategoryId); dto.CategoryName = c?.Name ?? "未分类"; }
        dto.TagNames = (await Task.WhenAll(a.TagIds.Select(async tid => (await _tagRepo.GetByIdAsync(tid))?.Name ?? ""))).Where(n => !string.IsNullOrEmpty(n)).ToList()!;
    }
}

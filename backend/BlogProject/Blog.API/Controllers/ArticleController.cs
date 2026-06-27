using Blog.Application.Services.Interfaces;
using Blog.Infrastructure.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ArticlesController : ControllerBase
{
    private readonly IArticleService _articleService;
    private readonly IRedisCacheService _cacheService;

    public ArticlesController(IArticleService articleService, IRedisCacheService cacheService)
    { _articleService = articleService; _cacheService = cacheService; }

    /// <summary>获取文章列表（支持分页、分类、标签、搜索、排序筛选）</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ArticleListDto>>>> GetArticles(
        [FromQuery] string? categoryId, [FromQuery] string? tagId,
        [FromQuery] string? search, [FromQuery] string? sort,
        [FromQuery] bool? pinned, [FromQuery] bool? featured,
        [FromQuery] bool? excludePinned,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _articleService.GetListAsync(new ArticleQueryRequest
        {
            CategoryId = categoryId, TagId = tagId, Search = search,
            Sort = sort, Pinned = pinned, Featured = featured, Page = page, PageSize = pageSize,
            ExcludePinned = excludePinned == true
        });
        return Ok(ApiResponse<PagedResult<ArticleListDto>>.Ok(result));
    }

    /// <summary>根据 ID 获取文章详情（含完整内容+HTML）</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ArticleDto>>> GetById(string id)
    {
        var article = await _articleService.GetByIdAsync(id);
        return article == null
            ? NotFound(ApiResponse<ArticleDto>.Fail("文章不存在"))
            : Ok(ApiResponse<ArticleDto>.Ok(article));
    }

    /// <summary>根据 Slug 获取文章详情</summary>
    [HttpGet("slug/{slug}")]
    public async Task<ActionResult<ApiResponse<ArticleDto>>> GetBySlug(string slug)
    {
        var article = await _articleService.GetBySlugAsync(slug);
        return article == null
            ? NotFound(ApiResponse<ArticleDto>.Fail("文章不存在"))
            : Ok(ApiResponse<ArticleDto>.Ok(article));
    }

    /// <summary>获取上一篇文章</summary>
    [HttpGet("{id}/prev")]
    public async Task<ActionResult<ApiResponse<ArticleDto?>>> GetPrev(string id)
        => Ok(ApiResponse<ArticleDto?>.Ok(await _articleService.GetPrevAsync(id)));

    /// <summary>获取下一篇文章</summary>
    [HttpGet("{id}/next")]
    public async Task<ActionResult<ApiResponse<ArticleDto?>>> GetNext(string id)
        => Ok(ApiResponse<ArticleDto?>.Ok(await _articleService.GetNextAsync(id)));

    /// <summary>获取相关推荐文章（同分类或同标签，默认4篇）</summary>
    [HttpGet("{id}/related")]
    public async Task<ActionResult<ApiResponse<List<ArticleListDto>>>> GetRelated(string id, [FromQuery] int limit = 4)
        => Ok(ApiResponse<List<ArticleListDto>>.Ok(await _articleService.GetRelatedAsync(id, limit)));

    /// <summary>获取文章归档（按年-月分组）</summary>
    [HttpGet("archive")]
    public async Task<ActionResult<ApiResponse<List<ArchiveDto>>>> GetArchive()
        => Ok(ApiResponse<List<ArchiveDto>>.Ok(await _articleService.GetArchiveAsync()));

    /// <summary>文章点赞（公开，每次调用 +1）</summary>
    [HttpPost("{id}/like")]
    public async Task<ActionResult<ApiResponse>> Like(string id)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var key = $"like:{id}:{ip}";
        // Redis 检查是否已点赞（1小时限制）
        var cached = await _cacheService.GetAsync<string>(key);
        if (cached != null)
            return Ok(ApiResponse<int>.Fail("您已经点过赞了"));

        await _articleService.LikeAsync(id);
        // 24小时限制：同 IP+同文章一天内只能赞一次
        await _cacheService.SetAsync(key, "1", TimeSpan.FromHours(24));

        // 获取最新点赞数返回
        var article = await _articleService.GetByIdAsync(id);
        return Ok(ApiResponse<object>.Ok(new { likes = article?.Likes ?? 0 }, "点赞成功"));
    }

    /// <summary>搜索文章</summary>
    [HttpGet("search")]
    public async Task<ActionResult<ApiResponse<PagedResult<ArticleListDto>>>> Search(
        [FromQuery] string q, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _articleService.GetListAsync(new ArticleQueryRequest { Search = q, Page = page, PageSize = pageSize });
        return Ok(ApiResponse<PagedResult<ArticleListDto>>.Ok(result));
    }
}

using Blog.Shared.DTOs;
using Blog.Shared.Requests;
using Blog.Shared.Responses;

namespace Blog.Application.Services.Interfaces;

/// <summary>
/// 文章服务接口 - 定义文章业务操作契约
/// </summary>
public interface IArticleService
{
    /// <summary>公开获取文章（增加浏览量）</summary>
    Task<ArticleDto?> GetByIdAsync(string id);

    /// <summary>管理员获取文章（不增加浏览量）</summary>
    Task<ArticleDto?> GetByIdAdminAsync(string id);

    /// <summary>根据 URL Slug 获取文章详情</summary>
    Task<ArticleDto?> GetBySlugAsync(string slug);

    /// <summary>获取文章列表（支持分类/标签/搜索/排序/分页）</summary>
    Task<PagedResult<ArticleListDto>> GetListAsync(ArticleQueryRequest request);

    /// <summary>获取上一篇文章</summary>
    Task<ArticleDto?> GetPrevAsync(string id);

    /// <summary>获取下一篇文章</summary>
    Task<ArticleDto?> GetNextAsync(string id);

    /// <summary>获取相关推荐文章（同分类或同标签）</summary>
    Task<List<ArticleListDto>> GetRelatedAsync(string id, int limit = 4);

    /// <summary>获取文章归档（按年月分组）</summary>
    Task<List<ArchiveDto>> GetArchiveAsync();

    /// <summary>创建新文章（Markdown → HTML 转换、生成摘要、更新分类标签计数、推送通知）</summary>
    Task<ArticleDto> CreateAsync(CreateArticleRequest request, string authorName);

    /// <summary>更新文章</summary>
    Task<ArticleDto> UpdateAsync(string id, UpdateArticleRequest request);

    /// <summary>软删除文章（移入回收站，可恢复）</summary>
    Task SoftDeleteAsync(string id);

    /// <summary>从回收站恢复文章</summary>
    Task RestoreAsync(string id);

    /// <summary>永久删除文章（从数据库彻底删除，不可恢复）</summary>
    Task PermanentDeleteAsync(string id);

    /// <summary>文章点赞</summary>
    Task LikeAsync(string id);

    /// <summary>获取回收站中的文章列表</summary>
    Task<PagedResult<ArticleListDto>> GetTrashAsync(int page = 1, int pageSize = 10);
}

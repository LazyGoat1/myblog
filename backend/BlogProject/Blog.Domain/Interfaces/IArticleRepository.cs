using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

/// <summary>
/// 文章仓储接口 - 定义文章数据访问契约
/// 由 Infrastructure 层的 ArticleRepository (MongoDB) 实现
/// </summary>
public interface IArticleRepository
{
    /// <summary>根据 ID 获取已发布的文章（排除已删除）</summary>
    Task<Article?> GetByIdAsync(string id);

    /// <summary>管理员根据 ID 获取文章（包含已删除的，用于恢复操作）</summary>
    Task<Article?> GetByIdAdminAsync(string id);

    /// <summary>根据 URL Slug 获取已发布的文章</summary>
    Task<Article?> GetBySlugAsync(string slug);

    /// <summary>获取文章列表（支持多条件筛选 + 分页 + 排序）</summary>
    /// <param name="categoryId">分类ID筛选</param>
    /// <param name="tagId">标签ID筛选</param>
    /// <param name="search">关键词搜索（匹配标题和内容）</param>
    /// <param name="sort">排序方式：popular=按浏览量，oldest=按创建时间升序，默认=置顶优先+时间倒序</param>
    /// <param name="pinned">是否只查置顶</param>
    /// <param name="featured">是否只查精选</param>
    /// <param name="page">页码（从1开始）</param>
    /// <param name="pageSize">每页条数</param>
    /// <returns>(文章列表, 总记录数)</returns>
    Task<(List<Article> Articles, long Total)> GetListAsync(
        string? categoryId = null, string? tagId = null, string? search = null, string? sort = null,
        bool? pinned = null, bool? featured = null, bool excludePinned = false, int page = 1, int pageSize = 10);

    /// <summary>获取当前文章的上一篇文章（按发布时间）</summary>
    Task<Article?> GetPrevAsync(string currentId);

    /// <summary>获取当前文章的下一篇文章（按发布时间）</summary>
    Task<Article?> GetNextAsync(string currentId);

    /// <summary>获取相关推荐文章（同分类或同标签，排除自身）</summary>
    /// <param name="articleId">当前文章ID</param>
    /// <param name="limit">推荐数量，默认4篇</param>
    Task<List<Article>> GetRelatedAsync(string articleId, int limit = 4);

    /// <summary>获取所有已发布文章的归档数据（用于按年-月分组）</summary>
    Task<List<Article>> GetArchiveAsync();

    /// <summary>创建新文章</summary>
    Task<Article> CreateAsync(Article article);

    /// <summary>更新文章</summary>
    Task UpdateAsync(string id, Article article);

    /// <summary>删除文章</summary>
    Task DeleteAsync(string id);

    /// <summary>增加浏览次数</summary>
    Task IncrementViewsAsync(string id);

    /// <summary>增加点赞数</summary>
    Task IncrementLikesAsync(string id);

    /// <summary>更新文章的评论计数</summary>
    Task UpdateCommentsCountAsync(string articleId, int count);

    /// <summary>软删除文章（移入回收站）</summary>
    Task SoftDeleteAsync(string id);

    /// <summary>从回收站恢复文章</summary>
    Task RestoreAsync(string id);

    /// <summary>永久删除文章（不可恢复）</summary>
    Task PermanentDeleteAsync(string id);

    /// <summary>取消所有文章的置顶（确保全局只有一篇置顶）</summary>
    Task UnpinAllAsync(string? exceptArticleId = null);

    /// <summary>获取回收站中的文章列表（仅管理员可见）</summary>
    Task<(List<Article> Articles, long Total)> GetTrashAsync(int page = 1, int pageSize = 10);
}

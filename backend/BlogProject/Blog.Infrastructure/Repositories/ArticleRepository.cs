using MongoDB.Driver;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Data;

namespace Blog.Infrastructure.Repositories;

/// <summary>
/// 文章仓储实现 - MongoDB
/// 封装对 articles 集合的查询与更新
/// - 公开查询自动过滤已删除/未发布的文章
/// - 支持多条件组合筛选（分类、标签、关键词、置顶、精选）
/// - 支持排序：默认置顶优先+最新，可选热门(popular)和最早(oldest)
/// - 软删除/恢复/永久删除 + 回收站查询
/// </summary>
public class ArticleRepository : IArticleRepository
{
    private readonly IMongoCollection<Article> _col;
    public ArticleRepository(MongoDbContext ctx) => _col = ctx.Articles;

    /// <summary>按 ID 查文章，排除已删除和未发布</summary>
    public async Task<Article?> GetByIdAsync(string id)
        => await _col.Find(a => a.Id == id && a.IsPublished && !a.IsDeleted).FirstOrDefaultAsync();

    /// <summary>按 Slug 查文章</summary>
    public async Task<Article?> GetBySlugAsync(string slug)
        => await _col.Find(a => a.Slug == slug && a.IsPublished).FirstOrDefaultAsync();

    /// <summary>管理员查询，包含已删除文章（用于恢复操作）</summary>
    public async Task<Article?> GetByIdAdminAsync(string id)
        => await _col.Find(a => a.Id == id).FirstOrDefaultAsync();

    /// <summary>文章列表，支持分类/标签/关键词/置顶/精选多条件组合筛选</summary>
    public async Task<(List<Article> Articles, long Total)> GetListAsync(
        string? categoryId, string? tagId, string? search, string? sort,
        bool? pinned, bool? featured, bool excludePinned = false, int page = 1, int pageSize = 10)
    {
        var fb = Builders<Article>.Filter;
        var filters = new List<FilterDefinition<Article>>
        {
            fb.Eq(a => a.IsPublished, true),  // 只查已发布
            fb.Ne(a => a.IsDeleted, true)      // 排除软删除
        };
        if (!string.IsNullOrEmpty(categoryId)) filters.Add(fb.Eq(a => a.CategoryId, categoryId));
        if (!string.IsNullOrEmpty(tagId)) filters.Add(fb.AnyEq(a => a.TagIds, tagId));
        if (!string.IsNullOrEmpty(search))
            filters.Add(fb.Or(
                fb.Regex(a => a.Title, new MongoDB.Bson.BsonRegularExpression(search, "i")),
                fb.Regex(a => a.Content, new MongoDB.Bson.BsonRegularExpression(search, "i"))));
        if (pinned.HasValue) filters.Add(fb.Eq(a => a.IsPinned, pinned.Value));
        if (featured.HasValue) filters.Add(fb.Eq(a => a.IsFeatured, featured.Value));
        if (excludePinned) filters.Add(fb.Ne(a => a.IsPinned, true));

        var filter = fb.And(filters);
        var total = await _col.CountDocumentsAsync(filter);
        var sortDef = sort switch
        {
            "popular" => Builders<Article>.Sort.Descending(a => a.Views),    // 热门优先
            "oldest" => Builders<Article>.Sort.Ascending(a => a.CreatedAt),  // 最早优先
            _ => Builders<Article>.Sort.Descending(a => a.IsPinned).Descending(a => a.CreatedAt) // 默认：置顶+最新
        };
        var articles = await _col.Find(filter).Sort(sortDef).Skip((page - 1) * pageSize).Limit(pageSize).ToListAsync();
        return (articles, total);
    }

    public async Task<Article?> GetPrevAsync(string currentId)
    {
        var cur = await _col.Find(a => a.Id == currentId).FirstOrDefaultAsync();
        if (cur == null) return null;
        return await _col.Find(a => a.CreatedAt < cur.CreatedAt && a.IsPublished && !a.IsDeleted && a.Id != currentId)
            .SortByDescending(a => a.CreatedAt).FirstOrDefaultAsync();
    }

    public async Task<Article?> GetNextAsync(string currentId)
    {
        var cur = await _col.Find(a => a.Id == currentId).FirstOrDefaultAsync();
        if (cur == null) return null;
        return await _col.Find(a => a.CreatedAt > cur.CreatedAt && a.IsPublished && !a.IsDeleted && a.Id != currentId)
            .SortBy(a => a.CreatedAt).FirstOrDefaultAsync();
    }

    public async Task<List<Article>> GetRelatedAsync(string articleId, int limit = 4)
    {
        var a = await _col.Find(a => a.Id == articleId).FirstOrDefaultAsync();
        if (a == null) return new();
        var fb = Builders<Article>.Filter;
        var filter = fb.And(
            fb.Eq(a => a.IsPublished, true), fb.Ne(a => a.Id, articleId),
            fb.Or(fb.Eq(a => a.CategoryId, a.CategoryId), fb.AnyIn(a => a.TagIds, a.TagIds)));
        return await _col.Find(filter).SortByDescending(a => a.CreatedAt).Limit(limit).ToListAsync();
    }

    public async Task<List<Article>> GetArchiveAsync()
        => await _col.Find(a => a.IsPublished && !a.IsDeleted).SortByDescending(a => a.CreatedAt).ToListAsync();

    public async Task<Article> CreateAsync(Article article) { await _col.InsertOneAsync(article); return article; }
    public async Task UpdateAsync(string id, Article article) => await _col.ReplaceOneAsync(a => a.Id == id, article);
    public async Task DeleteAsync(string id) => await _col.DeleteOneAsync(a => a.Id == id);

    public async Task IncrementViewsAsync(string id)
        => await _col.UpdateOneAsync(a => a.Id == id, Builders<Article>.Update.Inc(a => a.Views, 1));

    public async Task IncrementLikesAsync(string id)
        => await _col.UpdateOneAsync(a => a.Id == id, Builders<Article>.Update.Inc(a => a.Likes, 1));

    public async Task UpdateCommentsCountAsync(string articleId, int count)
        => await _col.UpdateOneAsync(a => a.Id == articleId, Builders<Article>.Update.Set(a => a.CommentsCount, count));

    public async Task SoftDeleteAsync(string id)
    {
        var update = Builders<Article>.Update.Set(a => a.IsDeleted, true).Set(a => a.DeletedAt, DateTime.UtcNow).Set(a => a.IsPublished, false);
        await _col.UpdateOneAsync(a => a.Id == id, update);
    }

    public async Task RestoreAsync(string id)
    {
        var update = Builders<Article>.Update.Set(a => a.IsDeleted, false).Set(a => a.DeletedAt, null).Set(a => a.IsPublished, true);
        await _col.UpdateOneAsync(a => a.Id == id, update);
    }

    public async Task UnpinAllAsync(string? exceptArticleId = null)
    {
        var f = Builders<Article>.Filter.Eq(a => a.IsPinned, true);
        if (exceptArticleId != null) f = f & Builders<Article>.Filter.Ne(a => a.Id, exceptArticleId);
        await _col.UpdateManyAsync(f, Builders<Article>.Update.Set(a => a.IsPinned, false));
    }

    public async Task PermanentDeleteAsync(string id) => await _col.DeleteOneAsync(a => a.Id == id);

    public async Task<(List<Article> Articles, long Total)> GetTrashAsync(int page = 1, int pageSize = 10)
    {
        var filter = Builders<Article>.Filter.Eq(a => a.IsDeleted, true);
        var total = await _col.CountDocumentsAsync(filter);
        var articles = await _col.Find(filter).SortByDescending(a => a.DeletedAt).Skip((page - 1) * pageSize).Limit(pageSize).ToListAsync();
        return (articles, total);
    }
}

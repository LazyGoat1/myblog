using MongoDB.Driver;

namespace Blog.Infrastructure.Data;

/// <summary>
/// MongoDB 索引初始化
/// 启动时自动创建，幂等（已存在则跳过）
/// - 文章：Slug唯一索引、分类+时间复合、标签、全文搜索、软删除
/// - 分类/标签：Slug唯一索引
/// - 评论：文章ID+时间复合索引
/// - 日志：时间倒序索引 + TTL 90天自动清理
/// - 配置：Key唯一索引
/// </summary>
public static class MongoIndexSetup
{
    public static async Task EnsureIndexesAsync(MongoDbContext ctx)
    {
        // 文章 Slug 唯一索引
        await ctx.Articles.Indexes.CreateOneAsync(new CreateIndexModel<Domain.Entities.Article>(
            Builders<Domain.Entities.Article>.IndexKeys.Ascending(a => a.Slug),
            new CreateIndexOptions { Unique = true, Sparse = true }));

        // 文章：分类 + 发布时间
        await ctx.Articles.Indexes.CreateOneAsync(new CreateIndexModel<Domain.Entities.Article>(
            Builders<Domain.Entities.Article>.IndexKeys.Ascending(a => a.CategoryId).Descending(a => a.CreatedAt)));

        // 文章：标签
        await ctx.Articles.Indexes.CreateOneAsync(new CreateIndexModel<Domain.Entities.Article>(
            Builders<Domain.Entities.Article>.IndexKeys.Ascending(a => a.TagIds)));

        // 文章：全文搜索（标题+内容+摘要）
        await ctx.Articles.Indexes.CreateOneAsync(new CreateIndexModel<Domain.Entities.Article>(
            Builders<Domain.Entities.Article>.IndexKeys.Text(a => a.Title).Text(a => a.Content).Text(a => a.Excerpt)));

        // 文章：软删除查询
        await ctx.Articles.Indexes.CreateOneAsync(new CreateIndexModel<Domain.Entities.Article>(
            Builders<Domain.Entities.Article>.IndexKeys.Ascending(a => a.IsDeleted).Descending(a => a.DeletedAt)));

        // 分类/标签 Slug 唯一
        await ctx.Categories.Indexes.CreateOneAsync(new CreateIndexModel<Domain.Entities.Category>(
            Builders<Domain.Entities.Category>.IndexKeys.Ascending(c => c.Slug), new CreateIndexOptions { Unique = true }));
        await ctx.Tags.Indexes.CreateOneAsync(new CreateIndexModel<Domain.Entities.Tag>(
            Builders<Domain.Entities.Tag>.IndexKeys.Ascending(t => t.Slug), new CreateIndexOptions { Unique = true }));

        // 评论：文章+时间
        await ctx.Comments.Indexes.CreateOneAsync(new CreateIndexModel<Domain.Entities.Comment>(
            Builders<Domain.Entities.Comment>.IndexKeys.Ascending(c => c.ArticleId).Descending(c => c.CreatedAt)));

        // 日志：时间倒序 + TTL 90天
        await ctx.SystemLogs.Indexes.CreateOneAsync(new CreateIndexModel<Domain.Entities.SystemLog>(
            Builders<Domain.Entities.SystemLog>.IndexKeys.Descending(l => l.Timestamp)));
        await ctx.SystemLogs.Indexes.CreateOneAsync(new CreateIndexModel<Domain.Entities.SystemLog>(
            Builders<Domain.Entities.SystemLog>.IndexKeys.Ascending(l => l.Timestamp),
            new CreateIndexOptions { ExpireAfter = TimeSpan.FromDays(90), Name = "ttl_90days" }));

        // 浏览记录：时间索引
        await ctx.VisitLogs.Indexes.CreateOneAsync(new CreateIndexModel<Domain.Entities.VisitLog>(
            Builders<Domain.Entities.VisitLog>.IndexKeys.Descending(l => l.Timestamp)));

        // 配置 Key 唯一
        await ctx.SiteConfigs.Indexes.CreateOneAsync(new CreateIndexModel<Domain.Entities.SiteConfig>(
            Builders<Domain.Entities.SiteConfig>.IndexKeys.Ascending(c => c.Key), new CreateIndexOptions { Unique = true }));
    }
}

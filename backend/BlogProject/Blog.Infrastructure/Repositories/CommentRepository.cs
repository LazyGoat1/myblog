using MongoDB.Driver;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Data;

namespace Blog.Infrastructure.Repositories;

/// <summary>
/// 评论仓储实现 - MongoDB
/// 只返回已审核通过的评论，防止垃圾评论展示
/// </summary>
public class CommentRepository : ICommentRepository
{
    private readonly IMongoCollection<Comment> _col;

    /// <summary>构造函数 - 获取 comments 集合</summary>
    public CommentRepository(MongoDbContext ctx) => _col = ctx.Comments;

    /// <summary>
    /// 获取指定文章的已审核评论，按时间倒序排列
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    public async Task<List<Comment>> GetByArticleIdAsync(string articleId)
        => await _col.Find(c => c.ArticleId == articleId && c.IsApproved)
            .SortByDescending(c => c.CreatedAt).ToListAsync();

    /// <summary>创建新评论（审核状态和时间戳由工厂方法设置）</summary>
    public async Task<Comment> CreateAsync(Comment comment)
    { await _col.InsertOneAsync(comment); return comment; }

    /// <summary>删除评论（软删除替代方案：可改为设置 IsApproved=false）</summary>
    public async Task DeleteAsync(string id)
        => await _col.DeleteOneAsync(c => c.Id == id);
}

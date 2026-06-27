using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

/// <summary>
/// 评论仓储接口 - 定义评论数据访问契约
/// </summary>
public interface ICommentRepository
{
    /// <summary>获取指定文章的评论列表（仅已审核通过的，按时间倒序）</summary>
    Task<List<Comment>> GetByArticleIdAsync(string articleId);

    /// <summary>创建新评论</summary>
    Task<Comment> CreateAsync(Comment comment);

    /// <summary>删除评论（物理删除或可改为软删除 IsApproved=false）</summary>
    Task DeleteAsync(string id);
}

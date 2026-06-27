using Blog.Shared.DTOs;
using Blog.Shared.Requests;

namespace Blog.Application.Services.Interfaces;

/// <summary>
/// 评论服务接口 - 定义评论业务操作契约
/// </summary>
public interface ICommentService
{
    /// <summary>获取指定文章的评论列表</summary>
    Task<List<CommentDto>> GetByArticleIdAsync(string articleId);

    /// <summary>发表评论（自动更新文章评论计数 + 推送实时通知）</summary>
    Task<CommentDto> CreateAsync(CreateCommentRequest request);

    /// <summary>删除评论</summary>
    Task DeleteAsync(string id);
}

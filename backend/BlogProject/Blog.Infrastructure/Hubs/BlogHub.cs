using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;

namespace Blog.Infrastructure.Hubs;

/// <summary>
/// 博客实时通知 Hub
/// 客户端连接此 Hub 可接收新文章、新评论的实时推送
/// 需要 JWT 认证，连接时自动加入 "BlogReaders" 组
/// </summary>
[Authorize]
public class BlogHub : Hub
{
    /// <summary>
    /// 客户端连接时：加入通用通知组 "BlogReaders"
    /// 所有登录用户都能收到新文章通知
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "BlogReaders");
        await base.OnConnectedAsync();
    }

    /// <summary>
    /// 客户端断开时：从通知组移除
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "BlogReaders");
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// 加入指定文章的评论通知组
    /// 前端进入文章详情页时调用，接收该文章的新评论通知
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    public async Task JoinArticleGroup(string articleId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"article_{articleId}");
    }

    /// <summary>
    /// 离开文章评论通知组
    /// 前端离开文章详情页时调用
    /// </summary>
    public async Task LeaveArticleGroup(string articleId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"article_{articleId}");
    }
}

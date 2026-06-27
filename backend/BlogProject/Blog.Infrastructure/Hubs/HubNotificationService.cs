using Microsoft.AspNetCore.SignalR;
using Blog.Shared.DTOs;

namespace Blog.Infrastructure.Hubs;

/// <summary>
/// SignalR 通知服务实现
/// 封装 HubContext 实现实时消息推送：
/// - 新文章通知所有读者
/// - 新评论通知阅读该文章的用户
/// - 系统日志推送给管理员
/// </summary>
public class HubNotificationService : IHubNotificationService
{
    private readonly IHubContext<BlogHub> _blogHub;
    private readonly IHubContext<LogHub> _logHub;

    public HubNotificationService(IHubContext<BlogHub> blogHub, IHubContext<LogHub> logHub)
    { _blogHub = blogHub; _logHub = logHub; }

    /// <summary>推送新文章通知到 "BlogReaders" 组（已登录用户）</summary>
    public async Task NotifyNewArticleAsync(ArticleListDto article)
        => await _blogHub.Clients.Group("BlogReaders").SendAsync("NewArticle", article);

    /// <summary>推送新评论通知到 "article_{id}" 组（正在阅读该文章的用户）</summary>
    public async Task NotifyNewCommentAsync(CommentDto comment)
        => await _blogHub.Clients.Group($"article_{comment.ArticleId}").SendAsync("NewComment", comment);

    /// <summary>推送日志到 "LogWatchers" 组（管理员专属）</summary>
    public async Task NotifyLogEntryAsync(SystemLogDto log)
        => await _logHub.Clients.Group("LogWatchers").SendAsync("NewLog", log);
}

using Blog.Shared.DTOs;

namespace Blog.Infrastructure.Hubs;

/// <summary>
/// SignalR 实时通知服务接口
/// 定义系统级别的实时推送能力
/// </summary>
public interface IHubNotificationService
{
    /// <summary>通知所有读者有新文章发布</summary>
    Task NotifyNewArticleAsync(ArticleListDto article);

    /// <summary>通知正在阅读某篇文章的用户有新评论</summary>
    Task NotifyNewCommentAsync(CommentDto comment);

    /// <summary>向管理员推送实时日志条目</summary>
    Task NotifyLogEntryAsync(SystemLogDto log);
}

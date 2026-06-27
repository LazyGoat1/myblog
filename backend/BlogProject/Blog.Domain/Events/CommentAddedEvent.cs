namespace Blog.Domain.Events;

/// <summary>
/// 评论添加领域事件
/// 当新评论发布时触发，通知 SignalR 实时推送
/// </summary>
public class CommentAddedEvent
{
    /// <summary>
    /// 评论 ID
    /// </summary>
    public string CommentId { get; set; } = string.Empty;

    /// <summary>
    /// 所属文章 ID
    /// </summary>
    public string ArticleId { get; set; } = string.Empty;

    /// <summary>
    /// 评论者
    /// </summary>
    public string Author { get; set; } = string.Empty;

    /// <summary>
    /// 事件发生时间
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

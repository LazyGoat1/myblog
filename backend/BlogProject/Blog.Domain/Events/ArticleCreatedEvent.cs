namespace Blog.Domain.Events;

/// <summary>
/// 文章创建领域事件
/// 当新文章被创建时触发，通知订阅者（如分类/标签计数更新、SignalR 通知等）
/// </summary>
public class ArticleCreatedEvent
{
    /// <summary>
    /// 文章 ID
    /// </summary>
    public string ArticleId { get; set; } = string.Empty;

    /// <summary>
    /// 文章标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 事件发生时间
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

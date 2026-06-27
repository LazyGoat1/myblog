namespace Blog.Domain.Events;

/// <summary>
/// 文章更新领域事件
/// 当文章信息被修改时触发
/// </summary>
public class ArticleUpdatedEvent
{
    /// <summary>
    /// 文章 ID
    /// </summary>
    public string ArticleId { get; set; } = string.Empty;

    /// <summary>
    /// 更新后的文章标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 事件发生时间
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

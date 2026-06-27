namespace Blog.Domain.ValueObjects;

/// <summary>
/// 时间线条目值对象
/// </summary>
public class TimelineEntry
{
    public string Year { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    /// <summary>无参构造（MongoDB 反序列化专用）</summary>
    public TimelineEntry() { }

    public TimelineEntry(string year, string title, string description = "")
    {
        Year = year ?? throw new ArgumentNullException(nameof(year));
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Description = description ?? "";
    }
}

namespace Blog.Shared.Requests;

/// <summary>日志查询请求</summary>
public class LogQueryRequest
{
    /// <summary>日志级别筛选（INFO/WARN/ERROR等）</summary>
    public string? Level { get; set; }
    /// <summary>起始时间</summary>
    public DateTime? StartDate { get; set; }
    /// <summary>截止时间</summary>
    public DateTime? EndDate { get; set; }
    /// <summary>页码</summary>
    public int Page { get; set; } = 1;
    /// <summary>每页条数（默认50）</summary>
    public int PageSize { get; set; } = 50;
}

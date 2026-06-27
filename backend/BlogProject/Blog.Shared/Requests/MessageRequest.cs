namespace Blog.Shared.Requests;

/// <summary>发布碎碎念请求</summary>
public class CreateMessageRequest
{
    /// <summary>说说内容（1-5000字符）</summary>
    public string Content { get; set; } = string.Empty;
    /// <summary>心情状态（可选）</summary>
    public string? Mood { get; set; }
    public List<string>? Images { get; set; }
}

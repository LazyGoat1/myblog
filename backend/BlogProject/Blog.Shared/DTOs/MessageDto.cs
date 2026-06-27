namespace Blog.Shared.DTOs;

/// <summary>碎碎念 DTO</summary>
public class MessageDto
{
    public string Id { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    /// <summary>心情状态（可选）</summary>
    public string? Mood { get; set; }
    public List<string> Images { get; set; } = new();
}

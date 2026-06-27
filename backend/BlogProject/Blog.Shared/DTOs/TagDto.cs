namespace Blog.Shared.DTOs;

/// <summary>标签 DTO</summary>
public class TagDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    /// <summary>使用该标签的文章数量</summary>
    public int ArticleCount { get; set; }
}

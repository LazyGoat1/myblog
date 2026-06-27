namespace Blog.Shared.DTOs;

/// <summary>分类 DTO</summary>
public class CategoryDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    /// <summary>该分类下的文章数量</summary>
    public int ArticleCount { get; set; }
}

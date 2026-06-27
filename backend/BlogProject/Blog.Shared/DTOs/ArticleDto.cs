namespace Blog.Shared.DTOs;

/// <summary>文章详情 DTO（含完整内容和 HTML）</summary>
public class ArticleDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Excerpt { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string ContentHtml { get; set; } = string.Empty;
    public string? Cover { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public List<string> TagIds { get; set; } = new();
    public List<string> TagNames { get; set; } = new();
    public string AuthorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int Views { get; set; }
    public int Likes { get; set; }
    public int CommentsCount { get; set; }
    public bool IsPinned { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPopular { get; set; }
}

/// <summary>文章列表项 DTO</summary>
public class ArticleListDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Excerpt { get; set; } = string.Empty;
    /// <summary>Markdown 正文（用于前端统计字数等）</summary>
    public string Content { get; set; } = string.Empty;
    public string? Cover { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public List<string> TagIds { get; set; } = new();
    public List<string> TagNames { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int Views { get; set; }
    public int Likes { get; set; }
    public int CommentsCount { get; set; }
    public bool IsPinned { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPopular { get; set; }
}

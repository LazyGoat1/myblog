namespace Blog.Shared.Requests;

/// <summary>
/// 创建文章请求模型
/// 用于管理员后台创建新文章
/// </summary>
public class CreateArticleRequest
{
    /// <summary>文章标题（必填，≤200字符）</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>文章摘要（可选，为空时自动从正文提取前200字）</summary>
    public string Excerpt { get; set; } = string.Empty;
    /// <summary>Markdown 格式正文内容（必填）</summary>
    public string Content { get; set; } = string.Empty;
    /// <summary>封面图片 URL（可选）</summary>
    public string? Cover { get; set; }
    /// <summary>所属分类 ID（必选）</summary>
    public string CategoryId { get; set; } = string.Empty;
    /// <summary>关联标签 ID 列表（可多选）</summary>
    public List<string> TagIds { get; set; } = new();
    /// <summary>是否置顶</summary>
    public bool IsPinned { get; set; }
    /// <summary>是否设为精选</summary>
    public bool IsFeatured { get; set; }
    /// <summary>是否直接发布（false=存为草稿）</summary>
    public bool IsPublished { get; set; } = true;
    /// <summary>SEO 关键词</summary>
    public List<string> Keywords { get; set; } = new();
}

/// <summary>
/// 更新文章请求模型
/// 字段与创建相同，用于覆盖已有文章的全部信息
/// </summary>
public class UpdateArticleRequest
{
    public string Title { get; set; } = string.Empty;
    public string Excerpt { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Cover { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public List<string> TagIds { get; set; } = new();
    public bool IsPinned { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsPublished { get; set; } = true;
    public List<string> Keywords { get; set; } = new();
}

/// <summary>
/// 文章列表查询请求模型
/// 所有字段均为可选，用于组合筛选
/// </summary>
public class ArticleQueryRequest
{
    /// <summary>按分类筛选</summary>
    public string? CategoryId { get; set; }
    /// <summary>按标签筛选</summary>
    public string? TagId { get; set; }
    /// <summary>关键词搜索（匹配标题+内容）</summary>
    public string? Search { get; set; }
    /// <summary>排序方式：popular=热门，oldest=最早，默认=置顶优先+最新</summary>
    public string? Sort { get; set; }
    /// <summary>只查置顶文章</summary>
    public bool? Pinned { get; set; }
    /// <summary>只查精选文章</summary>
    public bool? Featured { get; set; }
    /// <summary>页码（从1开始）</summary>
    public int Page { get; set; } = 1;
    /// <summary>每页条数</summary>
    public int PageSize { get; set; } = 10;
    public bool ExcludePinned { get; set; }
}

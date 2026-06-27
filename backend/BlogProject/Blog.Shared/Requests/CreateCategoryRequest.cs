namespace Blog.Shared.Requests;

/// <summary>创建/更新分类请求</summary>
public class CreateCategoryRequest
{
    /// <summary>分类名称（必填）</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>分类描述</summary>
    public string Description { get; set; } = string.Empty;
}

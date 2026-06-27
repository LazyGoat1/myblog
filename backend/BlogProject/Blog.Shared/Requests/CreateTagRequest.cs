namespace Blog.Shared.Requests;

/// <summary>创建/更新标签请求</summary>
public class CreateTagRequest
{
    /// <summary>标签名称（必填）</summary>
    public string Name { get; set; } = string.Empty;
}

namespace Blog.Shared.Requests;

/// <summary>添加/更新友链请求</summary>
public class CreateFriendLinkRequest
{
    /// <summary>站点名称</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>站点 URL</summary>
    public string Url { get; set; } = string.Empty;
    /// <summary>头像/图标 URL</summary>
    public string Avatar { get; set; } = string.Empty;
    /// <summary>站点描述</summary>
    public string Description { get; set; } = string.Empty;
}

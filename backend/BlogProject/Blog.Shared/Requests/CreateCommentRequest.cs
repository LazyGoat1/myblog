namespace Blog.Shared.Requests;

/// <summary>发表评论请求</summary>
public class CreateCommentRequest
{
    /// <summary>目标文章 ID</summary>
    public string ArticleId { get; set; } = string.Empty;
    /// <summary>评论者昵称</summary>
    public string Author { get; set; } = string.Empty;
    /// <summary>评论者头像 URL（可选）</summary>
    public string Avatar { get; set; } = string.Empty;
    /// <summary>评论内容（1-2000字符）</summary>
    public string Content { get; set; } = string.Empty;
}

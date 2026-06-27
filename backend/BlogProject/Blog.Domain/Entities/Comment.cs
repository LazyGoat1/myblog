using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Blog.Domain.Events;

namespace Blog.Domain.Entities;

/// <summary>
/// 评论实体 - 充血领域模型
/// </summary>
public class Comment
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; private set; } = string.Empty;

    /// <summary>
    /// 所属文章 ID
    /// </summary>
    public string ArticleId { get; private set; } = string.Empty;

    /// <summary>
    /// 评论者昵称（领域不变量：不能为空）
    /// </summary>
    public string Author { get; private set; } = string.Empty;

    /// <summary>
    /// 评论者头像 URL
    /// </summary>
    public string Avatar { get; private set; } = string.Empty;

    /// <summary>
    /// 评论内容（领域不变量：1-2000 字符）
    /// </summary>
    public string Content { get; private set; } = string.Empty;

    /// <summary>
    /// 评论时间
    /// </summary>
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    /// <summary>
    /// 点赞数
    /// </summary>
    public int Likes { get; private set; }

    /// <summary>
    /// 审核状态
    /// </summary>
    public bool IsApproved { get; private set; } = true;

    [BsonIgnore]
    private readonly List<object> _domainEvents = new();

    [BsonIgnore]
    public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();

    public Comment() { }

    /// <summary>
    /// 发表评论（工厂方法）
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <param name="author">评论者昵称</param>
    /// <param name="content">评论内容</param>
    /// <param name="avatar">头像 URL（可选）</param>
    /// <returns>新的评论实体</returns>
    /// <exception cref="ArgumentException">参数无效时抛出</exception>
    public static Comment Create(string articleId, string author, string content, string avatar = "")
    {
        if (string.IsNullOrWhiteSpace(articleId))
            throw new ArgumentException("文章 ID 不能为空", nameof(articleId));
        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("评论者昵称不能为空", nameof(author));
        if (string.IsNullOrWhiteSpace(content) || content.Length > 2000)
            throw new ArgumentException("评论内容必须在 1-2000 字符之间", nameof(content));

        var comment = new Comment
        {
            ArticleId = articleId,
            Author = author,
            Content = content,
            Avatar = avatar ?? "",
            CreatedAt = DateTime.UtcNow,
            IsApproved = true
        };

        comment._domainEvents.Add(new CommentAddedEvent
        {
            CommentId = comment.Id,
            ArticleId = comment.ArticleId,
            Author = comment.Author,
            Timestamp = comment.CreatedAt
        });

        return comment;
    }

    /// <summary>
    /// 审核通过
    /// </summary>
    public void Approve()
    {
        IsApproved = true;
    }

    /// <summary>
    /// 驳回评论
    /// </summary>
    public void Reject()
    {
        IsApproved = false;
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}

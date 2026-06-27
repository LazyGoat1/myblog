using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Blog.Domain.ValueObjects;

namespace Blog.Domain.Entities;

/// <summary>
/// 标签实体 - 充血领域模型
/// </summary>
public class Tag
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; private set; } = string.Empty;

    /// <summary>
    /// 标签名称
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// URL Slug（由名称自动生成）
    /// </summary>
    public string Slug { get; private set; } = string.Empty;

    /// <summary>
    /// 使用该标签的文章数
    /// </summary>
    public int ArticleCount { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public Tag() { }

    /// <summary>
    /// 创建新标签（工厂方法）
    /// </summary>
    /// <param name="name">标签名称</param>
    /// <exception cref="ArgumentException">名称为空时抛出</exception>
    public static Tag Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("标签名称不能为空", nameof(name));

        return new Tag
        {
            Name = name,
            Slug = Domain.ValueObjects.Slug.Create(name),
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// 更新标签名称
    /// </summary>
    public void Update(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("标签名称不能为空", nameof(name));

        Name = name;
        Slug = Domain.ValueObjects.Slug.Create(name);
    }

    /// <summary>
    /// 增加文章计数
    /// </summary>
    public void IncrementArticleCount()
    {
        ArticleCount++;
    }

    /// <summary>
    /// 减少文章计数
    /// </summary>
    public void DecrementArticleCount()
    {
        if (ArticleCount > 0) ArticleCount--;
    }
}

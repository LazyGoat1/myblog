using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Blog.Domain.ValueObjects;

namespace Blog.Domain.Entities;

/// <summary>
/// 分类实体 - 充血领域模型
/// 通过领域方法修改状态，保护业务不变量
/// </summary>
public class Category
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; private set; } = string.Empty;

    /// <summary>
    /// 分类名称（领域不变量：不能为空）
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// URL Slug（自动由名称生成）
    /// </summary>
    public string Slug { get; private set; } = string.Empty;

    /// <summary>
    /// 分类描述
    /// </summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>
    /// 文章数量（通过文章聚合根事件更新）
    /// </summary>
    public int ArticleCount { get; private set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public Category() { }

    /// <summary>
    /// 创建新分类（工厂方法）
    /// </summary>
    /// <param name="name">分类名称</param>
    /// <param name="description">分类描述</param>
    /// <exception cref="ArgumentException">名称为空时抛出</exception>
    public static Category Create(string name, string description = "")
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("分类名称不能为空", nameof(name));

        return new Category
        {
            Name = name,
            Slug = Domain.ValueObjects.Slug.Create(name),
            Description = description ?? "",
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// 更新分类信息
    /// </summary>
    public void Update(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("分类名称不能为空", nameof(name));

        Name = name;
        Slug = Domain.ValueObjects.Slug.Create(name);
        Description = description ?? "";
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

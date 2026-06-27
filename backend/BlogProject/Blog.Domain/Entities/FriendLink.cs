using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Blog.Domain.Entities;

/// <summary>
/// 友情链接实体 - 充血模型
/// </summary>
public class FriendLink
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;
    public string Url { get; private set; } = string.Empty;
    public string Avatar { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public int SortOrder { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public FriendLink() { }

    /// <summary>
    /// 创建友链（工厂方法）
    /// </summary>
    public static FriendLink Create(string name, string url, string avatar, string description, int sortOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("站点名称不能为空", nameof(name));
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("站点 URL 不能为空", nameof(url));

        return new FriendLink
        {
            Name = name,
            Url = url,
            Avatar = avatar ?? "",
            Description = description ?? "",
            SortOrder = sortOrder,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, string url, string avatar, string description, int sortOrder)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("站点名称不能为空", nameof(name));
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("站点 URL 不能为空", nameof(url));

        Name = name;
        Url = url;
        Avatar = avatar ?? "";
        Description = description ?? "";
        SortOrder = sortOrder;
    }
}

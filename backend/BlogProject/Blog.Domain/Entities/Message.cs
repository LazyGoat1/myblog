using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Blog.Domain.Entities;

/// <summary>
/// 碎碎念/说说实体
/// </summary>
public class Message
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; private set; } = string.Empty;

    public string Content { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public string? Mood { get; private set; }
    /// <summary>图片列表（Minio URL）</summary>
    public List<string> Images { get; private set; } = new();

    public Message() { }

    public static Message Create(string content, string? mood = null, List<string>? images = null)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("内容不能为空", nameof(content));
        if (content.Length > 5000)
            throw new ArgumentException("内容不能超过 5000 字符", nameof(content));

        return new Message
        {
            Content = content,
            Mood = mood,
            Images = images ?? new(),
            CreatedAt = DateTime.UtcNow
        };
    }
}

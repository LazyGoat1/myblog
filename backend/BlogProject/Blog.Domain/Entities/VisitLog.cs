using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Blog.Domain.Entities;

/// <summary>
/// 浏览记录 — 每次页面访问记录一条
/// </summary>
public class VisitLog
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; private set; } = ObjectId.GenerateNewId().ToString();

    /// <summary>访问路径</summary>
    public string Path { get; private set; } = string.Empty;

    /// <summary>IP 地址</summary>
    public string Ip { get; private set; } = string.Empty;

    /// <summary>User-Agent</summary>
    public string UserAgent { get; private set; } = string.Empty;

    /// <summary>来源 Referer</summary>
    public string? Referer { get; private set; }

    /// <summary>省份（IP 解析）</summary>
    public string? Province { get; set; }

    /// <summary>访问时间</summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    private VisitLog() { }

    public static VisitLog Record(string path, string ip, string userAgent, string? referer = null)
    {
        return new VisitLog { Path = path, Ip = ip, UserAgent = userAgent, Referer = referer, Timestamp = DateTime.UtcNow };
    }
}

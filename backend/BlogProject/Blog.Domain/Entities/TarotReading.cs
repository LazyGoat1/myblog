using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Blog.Domain.Entities;

/// <summary>
/// 塔罗占卜记录 — 每人每天限抽一次（IP 控制）
/// </summary>
public class TarotReading
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    /// <summary>用户 IP 地址</summary>
    public string Ip { get; set; } = string.Empty;

    /// <summary>抽牌日期（UTC，用于每日限制）</summary>
    public DateTime DrawDate { get; set; } = DateTime.UtcNow.Date;

    /// <summary>牌阵类型: single/three/celtic/lovers</summary>
    public string Spread { get; set; } = "single";

    /// <summary>抽到的牌 [{id, reversed}]</summary>
    public List<TarotCardResult> Cards { get; set; } = new();

    /// <summary>创建时间</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>单张牌的抽牌结果</summary>
public class TarotCardResult
{
    public string Id { get; set; } = string.Empty;
    public bool Reversed { get; set; }
}

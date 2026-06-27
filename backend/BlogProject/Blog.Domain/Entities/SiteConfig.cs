using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Blog.Domain.Entities;

/// <summary>
/// 站点配置聚合根 - 字典表模式（Key-Value）
/// 支持动态配置前端所有可变内容：
/// 站点名称、Logo、头像、背景图、主题色、导航菜单、社交链接、页脚等
///
/// 设计优势：
/// - 单一 MongoDB 集合存储，一次查询获取全部配置
/// - Redis 缓存提升读取性能
/// - 分组管理（general/profile/appearance/hero/footer/navigation/seo）
/// - 管理员后台可视化编辑，无需重启服务
/// - 前端启动时 fetch 一次，动态应用到页面
/// </summary>
public class SiteConfig
{
    /// <summary>MongoDB 文档主键（自动生成）</summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    /// <summary>配置键名（唯一标识，如 "site_name"）</summary>
    public string Key { get; private set; } = string.Empty;

    /// <summary>配置值（字符串存储，前端按需解析 JSON）</summary>
    public string Value { get; private set; } = string.Empty;

    /// <summary>配置分组：general / profile / appearance / hero / footer / navigation / seo</summary>
    public string Group { get; private set; } = string.Empty;

    /// <summary>配置项中文描述（后台管理用）</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>值类型提示：string / color / url / json / number / boolean，前端据此渲染控件</summary>
    public string ValueType { get; private set; } = "string";

    /// <summary>排序权重（数字越小越靠前）</summary>
    public int SortOrder { get; private set; }

    /// <summary>最后修改时间</summary>
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    [BsonRepresentation(BsonType.DateTime)]
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    private SiteConfig() { }

    /// <summary>创建配置项（工厂方法）</summary>
    public static SiteConfig Create(string key, string value, string group, string description, string valueType = "string", int sortOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("配置键不能为空", nameof(key));
        return new SiteConfig { Key = key, Value = value, Group = group, Description = description, ValueType = valueType, SortOrder = sortOrder, UpdatedAt = DateTime.UtcNow };
    }

    /// <summary>更新配置值</summary>
    public void UpdateValue(string value) { Value = value; UpdatedAt = DateTime.UtcNow; }
}

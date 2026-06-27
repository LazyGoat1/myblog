namespace Blog.Shared.DTOs;

/// <summary>
/// 站点配置 DTO
/// 用于前后端传输站点配置项
/// </summary>
public class SiteConfigDto
{
    public string Id { get; set; } = string.Empty;
    /// <summary>配置键名（唯一标识）</summary>
    public string Key { get; set; } = string.Empty;
    /// <summary>配置值</summary>
    public string Value { get; set; } = string.Empty;
    /// <summary>分组：general/profile/appearance/hero/footer/navigation/seo</summary>
    public string Group { get; set; } = string.Empty;
    /// <summary>中文描述</summary>
    public string Description { get; set; } = string.Empty;
    /// <summary>类型：string/color/url/json/number/boolean</summary>
    public string ValueType { get; set; } = "string";
    /// <summary>排序权重</summary>
    public int SortOrder { get; set; }
    /// <summary>修改时间</summary>
    public DateTime UpdatedAt { get; set; }
}

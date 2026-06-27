using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

/// <summary>
/// 站点配置仓储接口
/// </summary>
public interface ISiteConfigRepository
{
    /// <summary>获取全部配置项（按分组+排序权重排列）</summary>
    Task<List<SiteConfig>> GetAllAsync();

    /// <summary>根据分组获取配置</summary>
    Task<List<SiteConfig>> GetByGroupAsync(string group);

    /// <summary>根据 Key 获取单个配置</summary>
    Task<SiteConfig?> GetByKeyAsync(string key);

    /// <summary>批量保存配置（不存在则插入，存在则更新值）</summary>
    Task SaveAsync(SiteConfig config);

    /// <summary>批量保存多个配置</summary>
    Task SaveManyAsync(List<SiteConfig> configs);

    /// <summary>初始化默认配置（已有则跳过）</summary>
    Task InitializeDefaultsAsync();

    /// <summary>强制重置：删光所有数据并重建默认配置</summary>
    Task ResetDefaultsAsync();
}

using Blog.Shared.DTOs;

namespace Blog.Application.Services.Interfaces;

/// <summary>
/// 站点配置服务接口
/// </summary>
public interface ISiteConfigService
{
    /// <summary>获取全部配置（公开API，前端启动时调用）</summary>
    Task<Dictionary<string, string>> GetAllAsync();

    /// <summary>按分组获取配置（用于后台管理页面）</summary>
    Task<List<SiteConfigDto>> GetByGroupAsync(string group);

    /// <summary>管理员批量保存配置</summary>
    Task SaveAsync(List<SiteConfigDto> configs);

    /// <summary>初始化默认配置（已有数据则跳过）</summary>
    Task InitializeDefaultsAsync();

    /// <summary>强制重置为默认配置（删除旧数据）</summary>
    Task ResetDefaultsAsync();
}

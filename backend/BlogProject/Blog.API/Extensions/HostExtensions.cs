using Blog.Application.Services.Interfaces;

namespace Blog.API.Extensions;

/// <summary>
/// 应用启动初始化扩展
/// </summary>
public static class HostExtensions
{
    /// <summary>初始化站点配置默认值（首次启动自动创建）</summary>
    public static async Task InitializeSiteConfigAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var configService = scope.ServiceProvider.GetRequiredService<ISiteConfigService>();
        await configService.InitializeDefaultsAsync();
    }
}

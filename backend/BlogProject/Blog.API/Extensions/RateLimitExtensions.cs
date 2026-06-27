using AspNetCoreRateLimit;

namespace Blog.API.Extensions;

/// <summary>
/// API 频率限制配置扩展
/// 防止恶意请求，保护服务器资源
/// </summary>
public static class RateLimitExtensions
{
    public static IServiceCollection AddBlogRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMemoryCache();
        services.Configure<IpRateLimitOptions>(configuration.GetSection("IpRateLimiting"));
        services.Configure<IpRateLimitPolicies>(configuration.GetSection("IpRateLimitPolicies"));
        services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
        services.AddInMemoryRateLimiting();

        return services;
    }
}

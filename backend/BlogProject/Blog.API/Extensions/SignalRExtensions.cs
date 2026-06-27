using Blog.Infrastructure.Hubs;

namespace Blog.API.Extensions;

/// <summary>
/// SignalR 实时通信配置扩展
/// BlogHub：新文章、新评论通知
/// LogHub：系统日志实时推送（仅管理员）
/// </summary>
public static class SignalRExtensions
{
    public static IServiceCollection AddBlogSignalR(this IServiceCollection services, IWebHostEnvironment env)
    {
        services.AddSignalR(options =>
        {
            options.EnableDetailedErrors = env.IsDevelopment();
            options.MaximumReceiveMessageSize = 64 * 1024; // 64KB
        });

        return services;
    }

    /// <summary>映射 SignalR Hub 路由</summary>
    public static IEndpointRouteBuilder MapBlogHubs(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHub<BlogHub>($"{AppConstants.HubPrefix}/blog");
        endpoints.MapHub<LogHub>($"{AppConstants.HubPrefix}/log");
        return endpoints;
    }
}

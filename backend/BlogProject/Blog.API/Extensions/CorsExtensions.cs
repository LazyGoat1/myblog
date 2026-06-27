namespace Blog.API.Extensions;

/// <summary>
/// CORS 跨域配置扩展
/// </summary>
public static class CorsExtensions
{
    /// <summary>添加 CORS 策略：允许前端开发和生产环境访问</summary>
    public static IServiceCollection AddBlogCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:Origins").Get<string[]>()
            ?? new[] { "http://localhost:5173", "http://218.244.155.112:5173", "http://218.244.155.112", "https://218.244.155.112" };

        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy.WithOrigins(origins)
                      .AllowAnyMethod()
                      .AllowAnyHeader()
                      .AllowCredentials();
            });
        });

        return services;
    }
}

using NLog;
using NLog.Web;
using AspNetCoreRateLimit;
using Blog.Application;
using Blog.Infrastructure;
using Blog.Infrastructure.Middleware;
using Blog.API.Extensions;

var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
logger.Info("博客系统启动中...");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ===== 日志 =====
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    // ===== 基础服务 =====
    builder.Services.AddControllers()
        .AddJsonOptions(opt =>
        {
            opt.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
            opt.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        });
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddHealthChecks();

    // IP 解析 HttpClient
    builder.Services.AddHttpClient("ipApi", client =>
    {
        client.DefaultRequestHeaders.Add("User-Agent", "BlogAnalytics/1.0");
        client.BaseAddress = new Uri("http://ip-api.com");
    });

    // ===== 功能模块（已抽取到 Extensions/） =====
    builder.Services.AddBlogSwagger();
    builder.Services.AddBlogCors(builder.Configuration);
    builder.Services.AddBlogAuth(builder.Configuration);
    builder.Services.AddBlogRateLimiting(builder.Configuration);
    builder.Services.AddBlogSignalR(builder.Environment);

    // ===== DDD 分层注册 =====
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddApplication();

    var app = builder.Build();

    // ===== 启动初始化（Code First：自动建库、建表、建索引、种子数据）=====
    using (var scope = app.Services.CreateScope())
    {
        // MongoDB 索引（幂等：已有则跳过）
        var mongoCtx = scope.ServiceProvider.GetRequiredService<Blog.Infrastructure.Data.MongoDbContext>();
        await Blog.Infrastructure.Data.MongoIndexSetup.EnsureIndexesAsync(mongoCtx);

        // 站点配置字典表种子数据（已有则跳过）
        var configService = scope.ServiceProvider.GetRequiredService<Blog.Application.Services.Interfaces.ISiteConfigService>();
        await configService.InitializeDefaultsAsync();
    }

    // ===== 中间件管道 =====
    app.UseMiddleware<ExceptionMiddleware>();
    app.UseMiddleware<Blog.Infrastructure.Middleware.VisitLogMiddleware>();
    app.UseBlogSwagger();
    app.UseHttpsRedirection();
    app.UseCors("AllowFrontend");
    app.UseIpRateLimiting();
    app.UseAuthentication();
    app.UseAuthorization();

    // ===== 路由映射 =====
    app.MapControllers();
    app.MapBlogHubs();
    app.MapHealthChecks("/api/system/health-check");

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "博客系统启动失败");
    throw;
}
finally
{
    LogManager.Shutdown();
}

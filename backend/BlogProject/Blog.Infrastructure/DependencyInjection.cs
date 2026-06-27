using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Data;
using Blog.Infrastructure.Repositories;
using Blog.Infrastructure.Services;
using Blog.Infrastructure.Services.Interfaces;
using Blog.Infrastructure.Hubs;

namespace Blog.Infrastructure;

/// <summary>
/// 基础设施层依赖注入配置
/// 注册所有外部技术组件的实现：
/// MongoDB、SqlSugar/MySQL、Redis、Minio、JWT、SignalR 等
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// 添加基础设施层所有服务到 DI 容器
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // ===== MongoDB 配置 =====
        var mongoConn = configuration["MongoDB:ConnectionString"] ?? "mongodb://admin:root%40LETHE@218.244.155.112:27017";
        var mongoDb = configuration["MongoDB:DatabaseName"] ?? "BlogDB";
        services.AddSingleton(new MongoDbContext(mongoConn, mongoDb));

        // ===== SqlSugar / MySQL 配置 =====
        var mysqlConn = configuration["ConnectionStrings:MySql"]
            ?? "Server=218.244.155.112;Database=BlogDB;Uid=root;Pwd=root@LETHE;";
        var sqlSugarCtx = new SqlSugarContext(mysqlConn);
        sqlSugarCtx.InitializeDatabase(); // 自动建表 + 种子管理员
        services.AddSingleton(sqlSugarCtx);

        // ===== Redis 配置 =====
        var redisConn = configuration["Redis:ConnectionString"] ?? "218.244.155.112:6379,password=root@LETHE";
        var redis = ConnectionMultiplexer.Connect(redisConn);
        services.AddSingleton<IConnectionMultiplexer>(redis);

        // ===== Minio 对象存储配置 =====
        var minioEndpoint = configuration["Minio:Endpoint"] ?? "218.244.155.112:9000";
        var minioKey = configuration["Minio:AccessKey"] ?? "admin";
        var minioSecret = configuration["Minio:SecretKey"] ?? "admin123456";
        var minioPublic = configuration["Minio:PublicEndpoint"] ?? "http://218.244.155.112:9000";
        // Minio SDK WithEndpoint 只需要 host:port，不要加 http://
        services.AddSingleton<IMinioStorageService>(new MinioStorageService(minioEndpoint, minioKey, minioSecret, minioPublic));

        // ===== 技术能力服务（单例，线程安全） =====
        services.AddSingleton<IRedisCacheService, RedisCacheService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IMarkdownService, MarkdownService>();
        services.AddSingleton<IImageService, ImageService>();
        services.AddSingleton<IIpLocationService, IpLocationService>();
        services.AddScoped<NLogService>();
        services.AddSingleton<IHubNotificationService, HubNotificationService>();

        // ===== 仓储实现（Scoped，跟随数据库连接生命周期） =====
        services.AddScoped<IArticleRepository, ArticleRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<IAboutRepository, AboutRepository>();
        services.AddScoped<IFriendLinkRepository, FriendLinkRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ISystemLogRepository, SystemLogRepository>();
        services.AddScoped<ISiteConfigRepository, SiteConfigRepository>();
        services.AddScoped<ITarotRepository, TarotRepository>();

        return services;
    }
}

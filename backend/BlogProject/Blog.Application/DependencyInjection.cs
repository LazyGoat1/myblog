using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using FluentValidation.AspNetCore;
using Blog.Application.Mapping;
using Blog.Application.Services;
using Blog.Application.Services.Interfaces;

namespace Blog.Application;

/// <summary>
/// 应用层依赖注入配置
/// 注册 AutoMapper、FluentValidation 和所有应用服务
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// 添加应用层所有服务到 DI 容器
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // AutoMapper - 自动扫描 Profile 类
        services.AddAutoMapper(typeof(AutoMapperProfile).Assembly);

        // FluentValidation - 自动扫描验证器并集成 ASP.NET Core
        services.AddFluentValidationAutoValidation()
            .AddFluentValidationClientsideAdapters()
            .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // 业务服务注册（Scoped 生命周期，跟随请求）
        services.AddScoped<IArticleService, ArticleService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ITagService, TagService>();
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<IAboutService, AboutService>();
        services.AddScoped<IFriendLinkService, FriendLinkService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ISystemLogService, SystemLogService>();
        services.AddScoped<ISiteConfigService, SiteConfigService>();

        return services;
    }
}

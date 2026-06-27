using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Blog.API.Extensions;

/// <summary>
/// JWT 认证和授权配置扩展
/// 双 Token 策略：AccessToken（1小时）+ RefreshToken（7天）
/// SignalR 支持通过 QueryString 传递 Token
/// </summary>
public static class AuthExtensions
{
    public static IServiceCollection AddBlogAuth(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSecret = configuration["Jwt:Secret"] ?? "BlogSystem_SuperSecret_JwtKey_2026_MustBeLongEnough!";
        var jwtIssuer = configuration["Jwt:Issuer"] ?? "BlogSystem";
        var jwtAudience = configuration["Jwt:Audience"] ?? "BlogClient";

        // JWT 认证
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            // SignalR 支持：从 QueryString 读取 access_token
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;
                    if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments(AppConstants.HubPrefix))
                        context.Token = accessToken;
                    return Task.CompletedTask;
                }
            };
        });

        // 角色授权策略
        services.AddAuthorization(options =>
        {
            options.AddPolicy(AppConstants.Policies.RequireAdmin, policy =>
                policy.RequireRole(AppConstants.Roles.Admin));
        });

        return services;
    }
}

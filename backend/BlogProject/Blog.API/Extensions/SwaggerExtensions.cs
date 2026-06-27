using Microsoft.OpenApi.Models;

namespace Blog.API.Extensions;

/// <summary>
/// Swagger
/// </summary>
public static class SwaggerExtensions
{
    public static IServiceCollection AddBlogSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Blog API",
                Version = "v1",
                Description = "Blog System API with DDD Architecture"
            });

            // JWT Bearer 认证配置（Swagger UI 中可输入 Token 测试接口）
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "输入 JWT Token：Bearer {token}",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }

    /// <summary>仅在开发环境启用 Swagger UI</summary>
    public static IApplicationBuilder UseBlogSwagger(this IApplicationBuilder app)
    {
        if (app.ApplicationServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Blog API v1");
                options.RoutePrefix = "swagger";
            });
        }
        return app;
    }
}

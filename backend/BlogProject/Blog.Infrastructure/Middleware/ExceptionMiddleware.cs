using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Blog.Infrastructure.Services;
using Blog.Shared.Responses;

namespace Blog.Infrastructure.Middleware;

/// <summary>
/// 全局异常处理中间件
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            // 1. 先输出到控制台，确保能看到真实错误
            Console.WriteLine($"[ERROR] {DateTime.Now:HH:mm:ss} {context.Request.Method} {context.Request.Path}");
            Console.WriteLine($"[ERROR] {ex.GetType().Name}: {ex.Message}");
            if (ex.InnerException != null)
                Console.WriteLine($"[ERROR] Inner: {ex.InnerException.Message}");
            Console.WriteLine($"[ERROR] {ex.StackTrace}");

            // 2. 尝试写入 MongoDB（失败不影响响应）
            try
            {
                var logService = (NLogService?)context.RequestServices.GetService(typeof(NLogService));
                if (logService != null)
                    await logService.LogAsync("ERROR", ex.Message, "ExceptionMiddleware", ex,
                        context.Request.Path, context.Request.Method,
                        context.User?.Identity?.Name, context.Connection.RemoteIpAddress?.ToString());
            }
            catch { /* 日志记录失败不影响错误响应 */ }

            // 3. 返回统一响应
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = ApiResponse.Fail($"服务器错误: {ex.Message}");
            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            await context.Response.WriteAsync(json);
        }
    }
}

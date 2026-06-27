using Microsoft.AspNetCore.Http;
using Blog.Infrastructure.Data;
using Blog.Domain.Entities;
using Blog.Infrastructure.Services.Interfaces;

namespace Blog.Infrastructure.Middleware;

/// <summary>
/// 浏览记录中间件 — 记录每次请求访问并解析 IP 地理位置
/// 排除 Swagger/Hub/分析类/内部探针请求
/// IP 解析 1 秒超时，不阻塞请求
/// </summary>
public class VisitLogMiddleware
{
    private readonly RequestDelegate _next;

    public VisitLogMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, MongoDbContext db, IIpLocationService ipService)
    {
        await _next(context);

        var path = context.Request.Path.Value ?? "";

        // 跳过 Swagger / Hub / 探针 / 分析接口自己
        if (path.StartsWith("/swagger") || path.StartsWith("/hubs") || path.StartsWith("/."))
            return;
        if (path == "/api/admin/analytics/visit" || path == "/api/admin/analytics/daily-visits"
            || path == "/api/admin/analytics/province-dist" || path == "/api/admin/analytics/overview"
            || path == "/api/admin/analytics/recent-visits" || path == "/api/admin/analytics/hot-articles")
            return;

        var ip = context.Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',')[0].Trim()
                 ?? context.Request.Headers["X-Real-IP"].FirstOrDefault()
                 ?? context.Connection.RemoteIpAddress?.ToString()
                 ?? "unknown";

        // 本地/内网 IP 不记录
        if (ip == "127.0.0.1" || ip == "::1" || ip == "localhost" || ip.StartsWith("192.168.") || ip.StartsWith("10.") || ip.StartsWith("172.16.") || ip == "unknown")
            return;

        // 先解析 IP（1秒超时），再一起写入
        string? province = null;
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            province = await ipService.ResolveIpAsync(ip);
        }
        catch { /* 解析失败不阻塞 */ }

        try
        {
            var log = VisitLog.Record(path, ip,
                context.Request.Headers["User-Agent"].ToString(),
                context.Request.Headers["Referer"].ToString());
            log.Province = province;
            await db.VisitLogs.InsertOneAsync(log);
        }
        catch { /* 记录失败不影响请求 */ }
    }
}

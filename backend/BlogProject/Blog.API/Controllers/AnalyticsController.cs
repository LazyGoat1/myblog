using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;
using MongoDB.Bson;
using Blog.Infrastructure.Data;
using Blog.Shared.Constants;

namespace Blog.API.Controllers;

/// <summary>
/// 数据分析
/// </summary>
[ApiController]
[Route("api/admin/analytics")]
[Authorize(Policy = AppConstants.Policies.RequireAdmin)]
public class AnalyticsController : ControllerBase
{
    private readonly MongoDbContext _db;

    public AnalyticsController(MongoDbContext db) => _db = db;

    /// <summary>近7天每日访问量</summary>
    [HttpGet("daily-visits")]
    public async Task<IActionResult> DailyVisits()
    {
        var start = DateTime.UtcNow.Date.AddDays(-6);
        var logs = _db.VisitLogs;
        var data = new List<object>();
        for (var d = start; d <= DateTime.UtcNow.Date; d = d.AddDays(1))
        {
            var next = d.AddDays(1);
            var count = await logs.CountDocumentsAsync(l => l.Timestamp >= d && l.Timestamp < next);
            data.Add(new { date = d.ToString("MM-dd"), count });
        }
        return Ok(data);
    }

    /// <summary>省份分布 Top 10</summary>
    [HttpGet("province-dist")]
    public async Task<IActionResult> ProvinceDist()
    {
        var all = await _db.VisitLogs.Find(_ => true).Project(l => l.Province).ToListAsync();
        // 排除"本地"（内网IP）和空值
        var grouped = all.Where(p => !string.IsNullOrEmpty(p) && p != "本地")
            .GroupBy(p => p!)
            .Select(g => new { name = g.Key, value = g.Count() })
            .OrderByDescending(g => g.value).Take(10).ToList();
        return Ok(grouped);
    }

    /// <summary>文章热度 Top 10</summary>
    [HttpGet("hot-articles")]
    public async Task<IActionResult> HotArticles()
    {
        var articles = _db.Articles;
        var top = await articles.Find(a => a.IsPublished && !a.IsDeleted)
            .SortByDescending(a => a.Views).Limit(10)
            .Project(a => new { a.Id, a.Title, a.Views }).ToListAsync();
        return Ok(top);
    }

    /// <summary>记录一次页面访问（前端主动调用，无需认证）</summary>
    [AllowAnonymous]
    [HttpPost("visit")]
    public async Task<IActionResult> RecordVisit([FromBody] VisitRequest req)
    {
        var log = Domain.Entities.VisitLog.Record(req.Path ?? HttpContext.Request.Headers["Referer"].ToString(),
            HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            HttpContext.Request.Headers["User-Agent"].ToString());
        log.Province = req.Province;
        await _db.VisitLogs.InsertOneAsync(log);
        return Ok();
    }

    /// <summary>总览统计</summary>
    [HttpGet("overview")]
    public async Task<IActionResult> Overview()
    {
        var today = DateTime.UtcNow.Date;
        var visitLogs = _db.VisitLogs;
        var articles = _db.Articles;

        return Ok(new
        {
            todayVisits = await visitLogs.CountDocumentsAsync(l => l.Timestamp >= today),
            totalVisits = await visitLogs.CountDocumentsAsync(_ => true),
            totalArticles = await articles.CountDocumentsAsync(a => a.IsPublished && !a.IsDeleted),
            totalComments = await _db.Comments.CountDocumentsAsync(_ => true),
        });
    }

    /// <summary>最近访问记录</summary>
    [HttpGet("recent-visits")]
    public async Task<IActionResult> RecentVisits([FromQuery] int limit = 20)
    {
        var logs = await _db.VisitLogs.Find(_ => true)
            .SortByDescending(l => l.Timestamp).Limit(limit).ToListAsync();
        return Ok(logs.Select(l => new { l.Id, l.Path, l.Ip, l.Province, Timestamp = l.Timestamp.ToString("MM-dd HH:mm:ss") }));
    }
    /// <summary>生成测试数据（仅开发环境，方便验证仪表盘）</summary>
    [HttpPost("seed-test-data")]
    public async Task<IActionResult> SeedTestData()
    {
        var provinces = new[] { "广东", "北京", "上海", "浙江", "江苏", "四川", "湖北", "福建", "山东", "河南" };
        var paths = new[] { "/blog", "/blog/article/1", "/about", "/archive", "/search", "/categories" };
        var random = new Random();
        var logs = new List<Domain.Entities.VisitLog>();

        for (int i = 0; i < 200; i++)
        {
            var log = Domain.Entities.VisitLog.Record(
                paths[random.Next(paths.Length)],
                $"100.0.{random.Next(255)}.{random.Next(255)}",
                "Mozilla/5.0 Test"
            );
            log.Province = provinces[random.Next(provinces.Length)];
            log.Timestamp = DateTime.UtcNow.AddDays(-random.Next(7)).AddHours(-random.Next(24));
            logs.Add(log);
        }
        await _db.VisitLogs.InsertManyAsync(logs);
        return Ok(new { added = logs.Count, message = "已生成 200 条测试访客数据" });
    }
}

/// <summary>前端访问上报请求</summary>
public class VisitRequest
{
    public string? Path { get; set; }
    public string? Province { get; set; }
}

using Microsoft.AspNetCore.Mvc;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;

namespace Blog.API.Controllers;

/// <summary>
/// 塔罗占卜 API — IP 控制每人每天限抽一次
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TarotController : ControllerBase
{
    private readonly ITarotRepository _repo;

    public TarotController(ITarotRepository repo) => _repo = repo;

    /// <summary>检查今天是否已抽过牌</summary>
    [HttpGet("status")]
    public async Task<IActionResult> Status()
    {
        var ip = GetIp();
        var today = DateTime.UtcNow.Date;
        var reading = await _repo.GetTodayReadingAsync(ip, today);
        return Ok(new
        {
            canDraw = reading == null,
            todayReading = reading != null ? new
            {
                reading.Id, reading.Spread,
                Cards = reading.Cards,
                reading.CreatedAt
            } : null
        });
    }

    /// <summary>抽牌 — 保存到 MongoDB</summary>
    [HttpPost("draw")]
    public async Task<IActionResult> Draw([FromBody] DrawRequest req)
    {
        var ip = GetIp();
        var today = DateTime.UtcNow.Date;

        // 检查今天是否已抽
        var existing = await _repo.GetTodayReadingAsync(ip, today);
        if (existing != null)
            return BadRequest(new { message = "您今天已经抽过牌了，请明天再来！" });

        var reading = new TarotReading
        {
            Ip = ip,
            DrawDate = today,
            Spread = req.Spread ?? "single",
            Cards = req.Cards ?? new(),
            CreatedAt = DateTime.UtcNow
        };

        await _repo.SaveAsync(reading);
        return Ok(new { reading.Id, reading.Spread, reading.Cards, reading.CreatedAt, message = "抽牌成功！" });
    }

    /// <summary>获取本机IP的历史记录</summary>
    [HttpGet("history")]
    public async Task<IActionResult> History([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var ip = GetIp();
        var list = await _repo.GetHistoryAsync(ip, page, pageSize);
        return Ok(list.Select(r => new { r.Id, r.Spread, r.Cards, r.CreatedAt }));
    }

    /// <summary>删除一条记录</summary>
    [HttpDelete("history/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var ip = GetIp();
        await _repo.DeleteAsync(id, ip);
        return Ok(new { message = "已删除" });
    }

    private string GetIp()
    {
        return Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',')[0].Trim()
            ?? Request.Headers["X-Real-IP"].FirstOrDefault()
            ?? HttpContext.Connection.RemoteIpAddress?.ToString()
            ?? "unknown";
    }
}

/// <summary>抽牌请求</summary>
public class DrawRequest
{
    public string? Spread { get; set; }
    public List<TarotCardResult>? Cards { get; set; }
}

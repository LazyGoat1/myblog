using Blog.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class SystemController : ControllerBase
{
    private readonly ISystemLogService _logService;

    public SystemController(ISystemLogService logService)
    {
        _logService = logService;
    }

    /// <summary>
    /// 健康检查端点 - 用于监控系统运行状态
    /// </summary>
    [HttpGet("health")]
    public ActionResult<ApiResponse<object>> Health()
    {
        return Ok(ApiResponse<object>.Ok(new
        {
            Status = "运行正常",
            Timestamp = DateTime.UtcNow,
            Version = "1.0.0",
            Server = "218.244.155.112"
        }));
    }

    /// <summary>
    /// 获取系统日志（仅管理员可访问）
    /// 支持按级别、时间范围筛选和分页
    /// </summary>
    [Authorize(Policy = AppConstants.Policies.RequireAdmin)]
    [HttpGet("logs")]
    public async Task<ActionResult<ApiResponse<PagedResult<SystemLogDto>>>> GetLogs(
        [FromQuery] string? level,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var request = new LogQueryRequest
        {
            Level = level,
            StartDate = startDate,
            EndDate = endDate,
            Page = page,
            PageSize = pageSize
        };
        var result = await _logService.GetLogsAsync(request);
        return Ok(ApiResponse<PagedResult<SystemLogDto>>.Ok(result));
    }

    /// <summary>
    /// 清理过期日志（仅管理员可访问）
    /// </summary>
    [Authorize(Policy = AppConstants.Policies.RequireAdmin)]
    [HttpDelete("logs/clean")]
    public async Task<ActionResult<ApiResponse<long>>> CleanLogs([FromQuery] int daysOld = 30)
    {
        var deleted = await _logService.CleanOldLogsAsync(daysOld);
        return Ok(ApiResponse<long>.Ok(deleted, $"已删除 {deleted} 条超过 {daysOld} 天的旧日志"));
    }
}

using Blog.Shared.DTOs;
using Blog.Shared.Requests;
using Blog.Shared.Responses;

namespace Blog.Application.Services.Interfaces;

/// <summary>
/// 系统日志服务接口
/// </summary>
public interface ISystemLogService
{
    /// <summary>分页查询系统日志（支持级别和时间范围筛选）</summary>
    Task<PagedResult<SystemLogDto>> GetLogsAsync(LogQueryRequest request);

    /// <summary>清理指定天数之前的旧日志</summary>
    /// <param name="daysOld">保留最近 N 天，默认30天</param>
    /// <returns>删除的日志条数</returns>
    Task<long> CleanOldLogsAsync(int daysOld = 30);
}

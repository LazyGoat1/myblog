using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

/// <summary>
/// 系统日志仓储接口 - 定义日志数据访问契约
/// </summary>
public interface ISystemLogRepository
{
    /// <summary>分页查询日志，支持按级别和时间范围筛选</summary>
    /// <param name="level">日志级别（INFO/WARN/ERROR等）</param>
    /// <param name="startDate">起始时间</param>
    /// <param name="endDate">截止时间</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页条数，默认50</param>
    /// <returns>(日志列表, 总条数)</returns>
    Task<(List<SystemLog> Logs, long Total)> GetLogsAsync(
        string? level = null, DateTime? startDate = null, DateTime? endDate = null,
        int page = 1, int pageSize = 50);

    /// <summary>记录新日志</summary>
    Task<SystemLog> AddAsync(SystemLog log);

    /// <summary>删除指定日期之前的旧日志，返回删除条数</summary>
    Task<long> DeleteOlderThanAsync(DateTime date);
}

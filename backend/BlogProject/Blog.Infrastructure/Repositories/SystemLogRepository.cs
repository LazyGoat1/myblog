using MongoDB.Driver;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Data;

namespace Blog.Infrastructure.Repositories;

/// <summary>
/// 系统日志仓储实现 - MongoDB
/// 支持多条件筛选（级别、时间范围）和分页查询
/// 定期清理过期日志，防止存储膨胀
/// </summary>
public class SystemLogRepository : ISystemLogRepository
{
    private readonly IMongoCollection<SystemLog> _col;

    /// <summary>构造函数 - 获取 system_logs 集合</summary>
    public SystemLogRepository(MongoDbContext ctx) => _col = ctx.SystemLogs;

    /// <summary>
    /// 分页查询日志，支持按级别和时间范围筛选
    /// </summary>
    /// <param name="level">日志级别筛选（INFO/WARN/ERROR等）</param>
    /// <param name="startDate">起始时间</param>
    /// <param name="endDate">截止时间</param>
    /// <param name="page">页码</param>
    /// <param name="pageSize">每页条数，默认50</param>
    public async Task<(List<SystemLog> Logs, long Total)> GetLogsAsync(
        string? level = null, DateTime? startDate = null, DateTime? endDate = null,
        int page = 1, int pageSize = 50)
    {
        var fb = Builders<SystemLog>.Filter;
        var filters = new List<FilterDefinition<SystemLog>>();
        if (!string.IsNullOrEmpty(level)) filters.Add(fb.Eq(l => l.Level, level.ToUpperInvariant()));
        if (startDate.HasValue) filters.Add(fb.Gte(l => l.Timestamp, startDate.Value));
        if (endDate.HasValue) filters.Add(fb.Lte(l => l.Timestamp, endDate.Value));
        var filter = filters.Count > 0 ? fb.And(filters) : FilterDefinition<SystemLog>.Empty;
        var total = await _col.CountDocumentsAsync(filter);
        var logs = await _col.Find(filter).SortByDescending(l => l.Timestamp)
            .Skip((page - 1) * pageSize).Limit(pageSize).ToListAsync();
        return (logs, total);
    }

    /// <summary>记录新日志条目</summary>
    public async Task<SystemLog> AddAsync(SystemLog log)
    { await _col.InsertOneAsync(log); return log; }

    /// <summary>删除指定日期之前的旧日志，返回删除条数</summary>
    public async Task<long> DeleteOlderThanAsync(DateTime date)
    { var r = await _col.DeleteManyAsync(l => l.Timestamp < date); return r.DeletedCount; }
}

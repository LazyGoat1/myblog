using AutoMapper;
using Blog.Application.Services.Interfaces;
using Blog.Domain.Interfaces;
using Blog.Shared.DTOs;
using Blog.Shared.Requests;
using Blog.Shared.Responses;

namespace Blog.Application.Services;

/// <summary>
/// 系统日志服务实现
/// 从 MongoDB 读取日志，支持：
/// - 按级别筛选（INFO/WARN/ERROR）
/// - 按时间范围查询
/// - 分页返回
/// - 定期清理过期日志（默认30天）
/// </summary>
public class SystemLogService : ISystemLogService
{
    private readonly ISystemLogRepository _repo;
    private readonly IMapper _mapper;

    public SystemLogService(ISystemLogRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

    /// <summary>分页查询日志</summary>
    public async Task<PagedResult<SystemLogDto>> GetLogsAsync(LogQueryRequest request)
    {
        var (logs, total) = await _repo.GetLogsAsync(request.Level, request.StartDate, request.EndDate, request.Page, request.PageSize);
        return PagedResult<SystemLogDto>.From(_mapper.Map<List<SystemLogDto>>(logs), total, request.Page, request.PageSize);
    }

    /// <summary>清理 N 天前的旧日志，防止 MongoDB 膨胀</summary>
    public async Task<long> CleanOldLogsAsync(int daysOld = 30)
    {
        var cutoff = DateTime.UtcNow.AddDays(-daysOld);
        return await _repo.DeleteOlderThanAsync(cutoff);
    }
}

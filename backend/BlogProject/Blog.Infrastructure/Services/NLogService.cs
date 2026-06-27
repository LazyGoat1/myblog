using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Hubs;

namespace Blog.Infrastructure.Services;

/// <summary>
/// 自定义日志服务
/// 双通道记录：
/// 1. 写入 MongoDB system_logs 集合（前端可查询）
/// 2. 通过 SignalR 实时推送到管理员页面
/// NLog 仍负责控制台和文件日志（nlog.config 配置）
/// </summary>
public class NLogService
{
    private readonly ISystemLogRepository _logRepo;
    private readonly IHubNotificationService? _hub;

    public NLogService(ISystemLogRepository logRepo, IHubNotificationService? hub = null)
    { _logRepo = logRepo; _hub = hub; }

    /// <summary>记录日志到 MongoDB，可选推送到 SignalR</summary>
    public async Task LogAsync(string level, string message, string logger,
        Exception? exception = null, string? requestPath = null,
        string? requestMethod = null, string? userName = null, string? ipAddress = null)
    {
        var log = SystemLog.Record(level, message, logger, exception, requestPath, requestMethod, userName, ipAddress);
        await _logRepo.AddAsync(log);

        if (_hub != null)
        {
            await _hub.NotifyLogEntryAsync(new Shared.DTOs.SystemLogDto
            {
                Id = log.Id, Level = log.Level, Message = log.Message, Logger = log.Logger,
                Exception = log.Exception, RequestPath = log.RequestPath, RequestMethod = log.RequestMethod,
                UserName = log.UserName, IpAddress = log.IpAddress, Timestamp = log.Timestamp
            });
        }
    }
}

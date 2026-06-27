using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using Blog.Shared.Constants;

namespace Blog.Infrastructure.Hubs;

/// <summary>
/// 系统日志实时推送 Hub
/// 仅管理员可连接，接收服务器端实时日志流
/// 配合前端系统日志页面实现实时日志监控
/// </summary>
[Authorize(Policy = AppConstants.Policies.RequireAdmin)]
public class LogHub : Hub
{
    /// <summary>
    /// 管理员连接时：加入 "LogWatchers" 日志监听组
    /// 服务端通过 NLogService 将日志实时推送到此组
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "LogWatchers");
        await base.OnConnectedAsync();
    }

    /// <summary>
    /// 断开时：从监听组移除
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "LogWatchers");
        await base.OnDisconnectedAsync(exception);
    }
}

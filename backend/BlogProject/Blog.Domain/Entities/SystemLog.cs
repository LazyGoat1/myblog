using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Blog.Domain.Entities;

/// <summary>
/// 系统日志实体 - 可存储到 MongoDB 并在前端管理页面查看
/// </summary>
public class SystemLog
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; private set; } = string.Empty;

    /// <summary>
    /// 日志级别：TRACE / DEBUG / INFO / WARN / ERROR / FATAL
    /// </summary>
    public string Level { get; private set; } = string.Empty;

    /// <summary>
    /// 日志消息
    /// </summary>
    public string Message { get; private set; } = string.Empty;

    /// <summary>
    /// Logger 名称
    /// </summary>
    public string Logger { get; private set; } = string.Empty;

    /// <summary>
    /// 异常信息
    /// </summary>
    public string? Exception { get; private set; }

    /// <summary>
    /// 堆栈跟踪
    /// </summary>
    public string? StackTrace { get; private set; }

    /// <summary>
    /// 请求路径
    /// </summary>
    public string? RequestPath { get; private set; }

    /// <summary>
    /// 请求方法
    /// </summary>
    public string? RequestMethod { get; private set; }

    /// <summary>
    /// 操作用户
    /// </summary>
    public string? UserName { get; private set; }

    /// <summary>
    /// 客户端 IP
    /// </summary>
    public string? IpAddress { get; private set; }

    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; private set; } = DateTime.UtcNow;

    public SystemLog() { }

    /// <summary>
    /// 记录系统日志（工厂方法）
    /// </summary>
    public static SystemLog Record(
        string level, string message, string logger,
        Exception? exception = null, string? requestPath = null,
        string? requestMethod = null, string? userName = null,
        string? ipAddress = null)
    {
        return new SystemLog
        {
            Level = level.ToUpperInvariant(),
            Message = message,
            Logger = logger,
            Exception = exception?.Message,
            StackTrace = exception?.StackTrace,
            RequestPath = requestPath,
            RequestMethod = requestMethod,
            UserName = userName,
            IpAddress = ipAddress,
            Timestamp = DateTime.UtcNow
        };
    }
}

using Blog.Shared.DTOs;

namespace Blog.Application.Services.Interfaces;

/// <summary>
/// 碎碎念服务接口
/// </summary>
public interface IMessageService
{
    /// <summary>分页获取碎碎念列表（按时间倒序）</summary>
    Task<List<MessageDto>> GetAllAsync(int page = 1, int pageSize = 20);

    /// <summary>发布新碎碎念</summary>
    /// <param name="content">内容（1-5000字符）</param>
    /// <param name="mood">心情状态（可选）</param>
    Task<MessageDto> CreateAsync(string content, string? mood = null, List<string>? images = null);

    /// <summary>删除碎碎念</summary>
    Task DeleteAsync(string id);
}

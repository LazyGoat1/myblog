using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

/// <summary>
/// 碎碎念仓储接口 - 定义说说数据访问契约
/// </summary>
public interface IMessageRepository
{
    /// <summary>分页获取碎碎念列表（按时间倒序）</summary>
    Task<List<Message>> GetAllAsync(int page = 1, int pageSize = 20);

    /// <summary>发布新碎碎念</summary>
    Task<Message> CreateAsync(Message message);

    /// <summary>删除碎碎念</summary>
    Task DeleteAsync(string id);
}

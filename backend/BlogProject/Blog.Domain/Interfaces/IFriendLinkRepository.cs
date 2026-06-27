using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

/// <summary>
/// 友情链接仓储接口 - 定义友链数据访问契约
/// </summary>
public interface IFriendLinkRepository
{
    /// <summary>获取所有友链（按排序权重升序）</summary>
    Task<List<FriendLink>> GetAllAsync();

    /// <summary>根据 ID 获取单个友链</summary>
    Task<FriendLink?> GetByIdAsync(string id);

    /// <summary>添加新友链</summary>
    Task<FriendLink> CreateAsync(FriendLink link);

    /// <summary>更新友链信息</summary>
    Task UpdateAsync(string id, FriendLink link);

    /// <summary>删除友链</summary>
    Task DeleteAsync(string id);
}

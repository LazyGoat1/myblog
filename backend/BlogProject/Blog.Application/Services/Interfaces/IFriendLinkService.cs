using Blog.Shared.DTOs;
using Blog.Shared.Requests;

namespace Blog.Application.Services.Interfaces;

/// <summary>
/// 友情链接服务接口
/// </summary>
public interface IFriendLinkService
{
    /// <summary>获取所有友链（带 Redis 缓存，按排序权重升序）</summary>
    Task<List<FriendLinkDto>> GetAllAsync();

    /// <summary>根据 ID 获取单个友链</summary>
    Task<FriendLinkDto?> GetByIdAsync(string id);

    /// <summary>添加新友链</summary>
    Task<FriendLinkDto> CreateAsync(CreateFriendLinkRequest request);

    /// <summary>更新友链</summary>
    Task<FriendLinkDto> UpdateAsync(string id, CreateFriendLinkRequest request);

    /// <summary>删除友链</summary>
    Task DeleteAsync(string id);
}

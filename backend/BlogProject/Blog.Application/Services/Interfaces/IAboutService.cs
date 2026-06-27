using Blog.Shared.DTOs;
using Blog.Shared.Requests;

namespace Blog.Application.Services.Interfaces;

/// <summary>
/// 关于页面服务接口
/// </summary>
public interface IAboutService
{
    /// <summary>获取关于信息（带 Redis 缓存）</summary>
    Task<AboutDto?> GetAsync();

    /// <summary>保存关于信息（存在则更新，不存在则创建）</summary>
    Task<AboutDto> SaveAsync(SaveAboutRequest request);
}

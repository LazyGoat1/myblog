using Blog.Shared.DTOs;
using Blog.Shared.Requests;

namespace Blog.Application.Services.Interfaces;

/// <summary>
/// 标签服务接口 - 定义标签业务操作契约
/// </summary>
public interface ITagService
{
    /// <summary>获取所有标签（带 Redis 缓存）</summary>
    Task<List<TagDto>> GetAllAsync();

    /// <summary>根据 ID 获取标签详情</summary>
    Task<TagDto?> GetByIdAsync(string id);

    /// <summary>获取标签下的文章数量</summary>
    Task<int> GetArticleCountAsync(string id);

    /// <summary>创建新标签</summary>
    Task<TagDto> CreateAsync(CreateTagRequest request);

    /// <summary>更新标签</summary>
    Task<TagDto> UpdateAsync(string id, CreateTagRequest request);

    /// <summary>删除标签</summary>
    Task DeleteAsync(string id);
}

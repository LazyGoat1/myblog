using Blog.Shared.DTOs;
using Blog.Shared.Requests;

namespace Blog.Application.Services.Interfaces;

/// <summary>
/// 分类服务接口 - 定义分类业务操作契约
/// </summary>
public interface ICategoryService
{
    /// <summary>获取所有分类（带 Redis 缓存）</summary>
    Task<List<CategoryDto>> GetAllAsync();

    /// <summary>根据 ID 获取分类详情</summary>
    Task<CategoryDto?> GetByIdAsync(string id);

    /// <summary>获取分类下的文章数量</summary>
    Task<int> GetArticleCountAsync(string id);

    /// <summary>创建新分类</summary>
    Task<CategoryDto> CreateAsync(CreateCategoryRequest request);

    /// <summary>更新分类</summary>
    Task<CategoryDto> UpdateAsync(string id, CreateCategoryRequest request);

    /// <summary>删除分类</summary>
    Task DeleteAsync(string id);
}

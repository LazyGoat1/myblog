using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

/// <summary>
/// 分类仓储接口 - 定义分类数据访问契约
/// </summary>
public interface ICategoryRepository
{
    /// <summary>获取所有分类列表（按名称排序）</summary>
    Task<List<Category>> GetAllAsync();

    /// <summary>根据 ID 获取单个分类</summary>
    Task<Category?> GetByIdAsync(string id);

    /// <summary>创建新分类</summary>
    Task<Category> CreateAsync(Category category);

    /// <summary>更新分类信息</summary>
    Task UpdateAsync(string id, Category category);

    /// <summary>删除分类</summary>
    Task DeleteAsync(string id);

    /// <summary>更新分类下的文章计数（冗余字段，用于列表展示）</summary>
    Task UpdateArticleCountAsync(string categoryId, int count);
}

using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

/// <summary>
/// 标签仓储接口 - 定义标签数据访问契约
/// </summary>
public interface ITagRepository
{
    /// <summary>获取所有标签列表（按名称排序）</summary>
    Task<List<Tag>> GetAllAsync();

    /// <summary>根据 ID 获取单个标签</summary>
    Task<Tag?> GetByIdAsync(string id);

    /// <summary>创建新标签</summary>
    Task<Tag> CreateAsync(Tag tag);

    /// <summary>更新标签名称</summary>
    Task UpdateAsync(string id, Tag tag);

    /// <summary>删除标签</summary>
    Task DeleteAsync(string id);

    /// <summary>更新标签下的文章计数（冗余字段）</summary>
    Task UpdateArticleCountAsync(string tagId, int count);
}

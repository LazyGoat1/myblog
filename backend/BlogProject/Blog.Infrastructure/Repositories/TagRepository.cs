using MongoDB.Driver;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Data;
using TagEntity = Blog.Domain.Entities.Tag;

namespace Blog.Infrastructure.Repositories;

/// <summary>
/// 标签仓储实现 - MongoDB
/// 使用 TagEntity 别名避免与 MongoDB.Driver.Tag 命名冲突
/// </summary>
public class TagRepository : ITagRepository
{
    private readonly IMongoCollection<TagEntity> _col;

    /// <summary>构造函数 - 获取 tags 集合</summary>
    public TagRepository(MongoDbContext ctx) => _col = ctx.Tags;

    /// <summary>获取所有标签，按名称排序</summary>
    public async Task<List<TagEntity>> GetAllAsync()
        => await _col.Find(_ => true).SortBy(t => t.Name).ToListAsync();

    /// <summary>根据 ID 获取单个标签</summary>
    public async Task<TagEntity?> GetByIdAsync(string id)
        => await _col.Find(t => t.Id == id).FirstOrDefaultAsync();

    /// <summary>创建新标签（时间戳由工厂方法设置）</summary>
    public async Task<TagEntity> CreateAsync(TagEntity tag)
    { await _col.InsertOneAsync(tag); return tag; }

    /// <summary>更新标签名称</summary>
    public async Task UpdateAsync(string id, TagEntity tag)
        => await _col.ReplaceOneAsync(t => t.Id == id, tag);

    /// <summary>删除标签</summary>
    public async Task DeleteAsync(string id)
        => await _col.DeleteOneAsync(t => t.Id == id);

    /// <summary>更新标签下的文章计数</summary>
    public async Task UpdateArticleCountAsync(string tagId, int count)
        => await _col.UpdateOneAsync(t => t.Id == tagId, Builders<TagEntity>.Update.Set(t => t.ArticleCount, count));
}

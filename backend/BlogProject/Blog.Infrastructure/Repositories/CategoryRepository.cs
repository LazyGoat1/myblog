using MongoDB.Driver;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Data;

namespace Blog.Infrastructure.Repositories;

/// <summary>
/// 分类仓储实现 - MongoDB
/// 封装对 categories 集合的 CRUD 操作
/// </summary>
public class CategoryRepository : ICategoryRepository
{
    private readonly IMongoCollection<Category> _col;

    /// <summary>构造函数 - 从 MongoDbContext 获取集合引用</summary>
    public CategoryRepository(MongoDbContext ctx) => _col = ctx.Categories;

    /// <summary>获取所有分类，按名称排序</summary>
    public async Task<List<Category>> GetAllAsync()
        => await _col.Find(_ => true).SortBy(c => c.Name).ToListAsync();

    /// <summary>根据 ID 获取单个分类</summary>
    public async Task<Category?> GetByIdAsync(string id)
        => await _col.Find(c => c.Id == id).FirstOrDefaultAsync();

    /// <summary>创建新分类（时间戳由工厂方法设置）</summary>
    public async Task<Category> CreateAsync(Category category)
    { await _col.InsertOneAsync(category); return category; }

    /// <summary>更新分类信息</summary>
    public async Task UpdateAsync(string id, Category category)
        => await _col.ReplaceOneAsync(c => c.Id == id, category);

    /// <summary>删除分类</summary>
    public async Task DeleteAsync(string id)
        => await _col.DeleteOneAsync(c => c.Id == id);

    /// <summary>更新分类的文章计数（冗余字段，提升查询性能）</summary>
    public async Task UpdateArticleCountAsync(string categoryId, int count)
        => await _col.UpdateOneAsync(c => c.Id == categoryId, Builders<Category>.Update.Set(c => c.ArticleCount, count));
}

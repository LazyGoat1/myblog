using MongoDB.Driver;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Data;

namespace Blog.Infrastructure.Repositories;

/// <summary>
/// 关于信息仓储实现 - MongoDB 单例模式
/// 整个博客只存储一条关于信息记录
/// 首次保存时插入，之后更新覆盖
/// </summary>
public class AboutRepository : IAboutRepository
{
    private readonly IMongoCollection<About> _col;

    /// <summary>构造函数 - 获取 about 集合</summary>
    public AboutRepository(MongoDbContext ctx) => _col = ctx.About;

    /// <summary>获取关于信息（可能为 null，表示尚未配置）</summary>
    public async Task<About?> GetAsync()
        => await _col.Find(_ => true).FirstOrDefaultAsync();

    /// <summary>创建关于信息（首次设置时调用）</summary>
    public async Task<About> CreateAsync(About about)
    { await _col.InsertOneAsync(about); return about; }

    /// <summary>更新关于信息（覆盖已有记录）</summary>
    public async Task UpdateAsync(About about)
        => await _col.ReplaceOneAsync(a => a.Id == about.Id, about);
}

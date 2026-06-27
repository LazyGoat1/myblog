using MongoDB.Driver;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Data;

namespace Blog.Infrastructure.Repositories;

/// <summary>
/// 友情链接仓储实现 - MongoDB
/// 按排序权重升序返回，数值越小越靠前
/// </summary>
public class FriendLinkRepository : IFriendLinkRepository
{
    private readonly IMongoCollection<FriendLink> _col;

    /// <summary>构造函数 - 获取 friend_links 集合</summary>
    public FriendLinkRepository(MongoDbContext ctx) => _col = ctx.FriendLinks;

    /// <summary>获取所有友链，按排序权重升序</summary>
    public async Task<List<FriendLink>> GetAllAsync()
        => await _col.Find(_ => true).SortBy(l => l.SortOrder).ToListAsync();

    /// <summary>根据 ID 获取单个友链</summary>
    public async Task<FriendLink?> GetByIdAsync(string id)
        => await _col.Find(l => l.Id == id).FirstOrDefaultAsync();

    /// <summary>添加新友链</summary>
    public async Task<FriendLink> CreateAsync(FriendLink link)
    { await _col.InsertOneAsync(link); return link; }

    /// <summary>更新友链信息</summary>
    public async Task UpdateAsync(string id, FriendLink link)
        => await _col.ReplaceOneAsync(l => l.Id == id, link);

    /// <summary>删除友链</summary>
    public async Task DeleteAsync(string id)
        => await _col.DeleteOneAsync(l => l.Id == id);
}

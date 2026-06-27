using MongoDB.Driver;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Data;

namespace Blog.Infrastructure.Repositories;

/// <summary>
/// 碎碎念仓储实现 - MongoDB
/// 按时间倒序返回，支持分页
/// </summary>
public class MessageRepository : IMessageRepository
{
    private readonly IMongoCollection<Message> _col;

    /// <summary>构造函数 - 获取 messages 集合</summary>
    public MessageRepository(MongoDbContext ctx) => _col = ctx.Messages;

    /// <summary>分页获取碎碎念列表，最新在前</summary>
    public async Task<List<Message>> GetAllAsync(int page = 1, int pageSize = 20)
        => await _col.Find(_ => true)
            .SortByDescending(m => m.CreatedAt)
            .Skip((page - 1) * pageSize).Limit(pageSize).ToListAsync();

    /// <summary>发布新碎碎念</summary>
    public async Task<Message> CreateAsync(Message message)
    { await _col.InsertOneAsync(message); return message; }

    /// <summary>删除碎碎念</summary>
    public async Task DeleteAsync(string id)
        => await _col.DeleteOneAsync(m => m.Id == id);
}

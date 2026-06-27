using MongoDB.Driver;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;

namespace Blog.Infrastructure.Repositories;

/// <summary>
/// 塔罗占卜仓储实现 - MongoDB
/// </summary>
public class TarotRepository : ITarotRepository
{
    private readonly IMongoCollection<TarotReading> _col;
    public TarotRepository(Data.MongoDbContext ctx) => _col = ctx.TarotReadings;

    public async Task<TarotReading?> GetTodayReadingAsync(string ip, DateTime today)
    {
        var tomorrow = today.AddDays(1);
        return await _col.Find(r => r.Ip == ip && r.DrawDate >= today && r.DrawDate < tomorrow)
            .FirstOrDefaultAsync();
    }

    public async Task<List<TarotReading>> GetHistoryAsync(string ip, int page = 1, int pageSize = 20)
        => await _col.Find(r => r.Ip == ip)
            .SortByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize).Limit(pageSize).ToListAsync();

    public async Task<TarotReading> SaveAsync(TarotReading reading)
    { await _col.InsertOneAsync(reading); return reading; }

    public async Task DeleteAsync(string id, string ip)
        => await _col.DeleteOneAsync(r => r.Id == id && r.Ip == ip);
}

using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

/// <summary>
/// 塔罗占卜仓储接口
/// </summary>
public interface ITarotRepository
{
    /// <summary>获取指定IP今天的抽牌记录（用于判断是否已抽）</summary>
    Task<TarotReading?> GetTodayReadingAsync(string ip, DateTime today);

    /// <summary>获取指定IP的历史记录</summary>
    Task<List<TarotReading>> GetHistoryAsync(string ip, int page = 1, int pageSize = 20);

    /// <summary>保存抽牌记录</summary>
    Task<TarotReading> SaveAsync(TarotReading reading);

    /// <summary>删除记录</summary>
    Task DeleteAsync(string id, string ip);
}

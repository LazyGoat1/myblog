namespace Blog.Infrastructure.Services.Interfaces;

/// <summary>
/// Redis 缓存服务接口
/// 提供热点数据缓存、Token 黑名单管理能力
/// </summary>
public interface IRedisCacheService
{
    /// <summary>从缓存获取数据并反序列化</summary>
    Task<T?> GetAsync<T>(string key) where T : class;

    /// <summary>将数据序列化后存入缓存</summary>
    /// <param name="key">缓存键</param>
    /// <param name="value">数据</param>
    /// <param name="expiry">过期时间，默认为null（使用默认30分钟）</param>
    Task SetAsync<T>(string key, T value, TimeSpan? expiry = null) where T : class;

    /// <summary>删除单个缓存键</summary>
    Task RemoveAsync(string key);

    /// <summary>按模式批量删除缓存键（如 "articles:*"）</summary>
    Task RemoveByPatternAsync(string pattern);

    /// <summary>检查缓存键是否存在</summary>
    Task<bool> ExistsAsync(string key);

    /// <summary>将Token加入黑名单（用户登出时调用）</summary>
    /// <param name="token">JWT Token</param>
    /// <param name="expiry">黑名单有效期</param>
    Task AddToBlacklistAsync(string token, TimeSpan expiry);

    /// <summary>检查Token是否已被拉黑</summary>
    Task<bool> IsBlacklistedAsync(string token);
}

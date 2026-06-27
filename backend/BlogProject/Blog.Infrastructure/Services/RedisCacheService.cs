using System.Text.Json;
using StackExchange.Redis;
using Blog.Infrastructure.Services.Interfaces;
using Blog.Shared.Constants;

namespace Blog.Infrastructure.Services;

/// <summary>
/// Redis 缓存服务实现
/// 使用 StackExchange.Redis 操作 Redis，提供：
/// - 热点数据缓存（分类/标签/友链/关于信息）
/// - JWT Token 黑名单（登出后失效）
/// - 缓存模式匹配批量删除
/// 缓存默认过期时间 30 分钟，可通过参数覆盖
/// </summary>
public class RedisCacheService : IRedisCacheService
{
    private readonly IDatabase _db;
    private readonly IConnectionMultiplexer _redis;

    /// <summary>
    /// 构造函数 - 注入 Redis 连接
    /// </summary>
    /// <param name="redis">StackExchange.Redis 连接多路复用器</param>
    public RedisCacheService(IConnectionMultiplexer redis)
    {
        _redis = redis;
        _db = redis.GetDatabase();
    }

    /// <summary>
    /// 从 Redis 读取缓存数据并反序列化为指定类型
    /// </summary>
    /// <typeparam name="T">目标类型</typeparam>
    /// <param name="key">缓存键</param>
    /// <returns>反序列化的对象，缓存未命中返回 null</returns>
    public async Task<T?> GetAsync<T>(string key) where T : class
    {
        var value = await _db.StringGetAsync(key);
        if (value.IsNullOrEmpty) return null;
        return JsonSerializer.Deserialize<T>(value!);
    }

    /// <summary>
    /// 将数据序列化为 JSON 存入 Redis
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    /// <param name="key">缓存键</param>
    /// <param name="value">要缓存的数据</param>
    /// <param name="expiry">过期时间，默认 30 分钟</param>
    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null) where T : class
    {
        var json = JsonSerializer.Serialize(value);
        await _db.StringSetAsync(key, json, expiry ?? TimeSpan.FromMinutes(30));
    }

    /// <summary>
    /// 删除单个缓存键
    /// </summary>
    public async Task RemoveAsync(string key) => await _db.KeyDeleteAsync(key);

    /// <summary>
    /// 按模式批量删除缓存（如 "articles:*" 匹配所有文章相关缓存）
    /// 通常在文章增删改后调用，保证数据一致性
    /// </summary>
    /// <param name="pattern">匹配模式</param>
    public async Task RemoveByPatternAsync(string pattern)
    {
        var server = _redis.GetServer(_redis.GetEndPoints().First());
        var keys = server.Keys(pattern: $"*{pattern}*");
        foreach (var key in keys) { await _db.KeyDeleteAsync(key); }
    }

    /// <summary>
    /// 检查缓存键是否存在
    /// </summary>
    public async Task<bool> ExistsAsync(string key) => await _db.KeyExistsAsync(key);

    /// <summary>
    /// 将 JWT Token 加入黑名单（用户登出时调用）
    /// 黑名单有效期与 Token 剩余有效期一致
    /// </summary>
    /// <param name="token">JWT 访问令牌</param>
    /// <param name="expiry">黑名单有效期</param>
    public async Task AddToBlacklistAsync(string token, TimeSpan expiry)
    {
        var key = string.Format(AppConstants.RedisKeys.TokenBlacklist, token);
        await _db.StringSetAsync(key, "revoked", expiry);
    }

    /// <summary>
    /// 检查 Token 是否已被拉黑（登出后不可再使用）
    /// </summary>
    /// <param name="token">JWT 访问令牌</param>
    /// <returns>true 表示已失效</returns>
    public async Task<bool> IsBlacklistedAsync(string token)
    {
        var key = string.Format(AppConstants.RedisKeys.TokenBlacklist, token);
        return await _db.KeyExistsAsync(key);
    }
}

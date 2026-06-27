using AutoMapper;
using Blog.Application.Services.Interfaces;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Services.Interfaces;
using Blog.Shared.DTOs;

namespace Blog.Application.Services;

/// <summary>
/// 站点配置服务实现
/// - 读取时优先 Redis 缓存（1小时），提升访问速度
/// - 写入时先存 MongoDB，再清 Redis，保证数据一致
/// - 首次启动自动初始化 30+ 默认配置项
/// </summary>
public class SiteConfigService : ISiteConfigService
{
    private readonly ISiteConfigRepository _repo;
    private readonly IRedisCacheService _cache;
    private readonly IMapper _mapper;
    private const string CacheKey = "site_config";

    public SiteConfigService(ISiteConfigRepository repo, IRedisCacheService cache, IMapper mapper)
    { _repo = repo; _cache = cache; _mapper = mapper; }

    /// <summary>获取全部配置字典（前端用 {key: value} 格式）</summary>
    public async Task<Dictionary<string, string>> GetAllAsync()
    {
        var cached = await _cache.GetAsync<Dictionary<string, string>>(CacheKey);
        if (cached != null) return cached;

        var list = await _repo.GetAllAsync();
        var dict = list.ToDictionary(c => c.Key, c => c.Value);

        await _cache.SetAsync(CacheKey, dict, TimeSpan.FromHours(1));
        return dict;
    }

    public async Task<List<SiteConfigDto>> GetByGroupAsync(string group)
        => _mapper.Map<List<SiteConfigDto>>(await _repo.GetByGroupAsync(group));

    /// <summary>批量保存，写入后清缓存</summary>
    public async Task SaveAsync(List<SiteConfigDto> configs)
    {
        var entities = configs.Select(dto =>
            SiteConfig.Create(dto.Key, dto.Value, dto.Group, dto.Description, dto.ValueType, dto.SortOrder)).ToList();
        await _repo.SaveManyAsync(entities);
        await _cache.RemoveAsync(CacheKey); // 清缓存，下次读取重新加载
    }

    public async Task InitializeDefaultsAsync() => await _repo.InitializeDefaultsAsync();
    public async Task ResetDefaultsAsync() { await _repo.ResetDefaultsAsync(); await _cache.RemoveAsync(CacheKey); }
}

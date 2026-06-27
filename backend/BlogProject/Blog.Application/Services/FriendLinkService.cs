using AutoMapper;
using Blog.Application.Services.Interfaces;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Services.Interfaces;
using Blog.Shared.Constants;
using Blog.Shared.DTOs;
using Blog.Shared.Requests;

namespace Blog.Application.Services;

/// <summary>
/// 友情链接服务
/// </summary>
public class FriendLinkService : IFriendLinkService
{
    private readonly IFriendLinkRepository _repo;
    private readonly IMapper _mapper;
    private readonly IRedisCacheService _cache;

    public FriendLinkService(IFriendLinkRepository repo, IMapper mapper, IRedisCacheService cache)
    { _repo = repo; _mapper = mapper; _cache = cache; }

    public async Task<List<FriendLinkDto>> GetAllAsync()
    {
        var cached = await _cache.GetAsync<List<FriendLinkDto>>(AppConstants.RedisKeys.LinkCache);
        if (cached != null) return cached;
        var list = _mapper.Map<List<FriendLinkDto>>(await _repo.GetAllAsync());
        await _cache.SetAsync(AppConstants.RedisKeys.LinkCache, list, TimeSpan.FromHours(1));
        return list;
    }

    public Task<FriendLinkDto?> GetByIdAsync(string id) =>
        Task.FromResult(_repo.GetByIdAsync(id).Result is { } l ? _mapper.Map<FriendLinkDto>(l) : null)!;

    public async Task<FriendLinkDto> CreateAsync(CreateFriendLinkRequest r)
    {
        var link = FriendLink.Create(r.Name, r.Url, r.Avatar, r.Description);
        await _repo.CreateAsync(link);
        await _cache.RemoveAsync(AppConstants.RedisKeys.LinkCache);
        return _mapper.Map<FriendLinkDto>(link);
    }

    public async Task<FriendLinkDto> UpdateAsync(string id, CreateFriendLinkRequest r)
    {
        var l = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("友链不存在");
        l.Update(r.Name, r.Url, r.Avatar, r.Description, 0);
        await _repo.UpdateAsync(id, l);
        await _cache.RemoveAsync(AppConstants.RedisKeys.LinkCache);
        return _mapper.Map<FriendLinkDto>(l);
    }

    public async Task DeleteAsync(string id)
    {
        await _repo.DeleteAsync(id);
        await _cache.RemoveAsync(AppConstants.RedisKeys.LinkCache);
    }
}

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
/// 标签服务
/// </summary>
public class TagService : ITagService
{
    private readonly ITagRepository _repo;
    private readonly IMapper _mapper;
    private readonly IRedisCacheService _cache;

    public TagService(ITagRepository repo, IMapper mapper, IRedisCacheService cache)
    { _repo = repo; _mapper = mapper; _cache = cache; }

    public async Task<List<TagDto>> GetAllAsync()
    {
        var cached = await _cache.GetAsync<List<TagDto>>(AppConstants.RedisKeys.TagCache);
        if (cached != null) return cached;
        var list = _mapper.Map<List<TagDto>>(await _repo.GetAllAsync());
        await _cache.SetAsync(AppConstants.RedisKeys.TagCache, list, TimeSpan.FromHours(1));
        return list;
    }

    public async Task<TagDto?> GetByIdAsync(string id)
    {
        var t = await _repo.GetByIdAsync(id);
        return t == null ? null : _mapper.Map<TagDto>(t);
    }

    public async Task<int> GetArticleCountAsync(string id)
    {
        var t = await _repo.GetByIdAsync(id);
        return t?.ArticleCount ?? 0;
    }

    public async Task<TagDto> CreateAsync(CreateTagRequest request)
    {
        var tag = Tag.Create(request.Name);
        await _repo.CreateAsync(tag);
        await _cache.RemoveAsync(AppConstants.RedisKeys.TagCache);
        return _mapper.Map<TagDto>(tag);
    }

    public async Task<TagDto> UpdateAsync(string id, CreateTagRequest request)
    {
        var t = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("标签不存在");
        t.Update(request.Name);
        await _repo.UpdateAsync(id, t);
        await _cache.RemoveAsync(AppConstants.RedisKeys.TagCache);
        return _mapper.Map<TagDto>(t);
    }

    public async Task DeleteAsync(string id)
    {
        await _repo.DeleteAsync(id);
        await _cache.RemoveAsync(AppConstants.RedisKeys.TagCache);
    }
}

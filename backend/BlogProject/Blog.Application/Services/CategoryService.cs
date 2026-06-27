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
/// 分类服务
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;
    private readonly IMapper _mapper;
    private readonly IRedisCacheService _cache;

    public CategoryService(ICategoryRepository repo, IMapper mapper, IRedisCacheService cache)
    { _repo = repo; _mapper = mapper; _cache = cache; }

    public async Task<List<CategoryDto>> GetAllAsync()
    {
        var cached = await _cache.GetAsync<List<CategoryDto>>(AppConstants.RedisKeys.CategoryCache);
        if (cached != null) return cached;
        var list = _mapper.Map<List<CategoryDto>>(await _repo.GetAllAsync());
        await _cache.SetAsync(AppConstants.RedisKeys.CategoryCache, list, TimeSpan.FromHours(1));
        return list;
    }

    public async Task<CategoryDto?> GetByIdAsync(string id)
    {
        var c = await _repo.GetByIdAsync(id);
        return c == null ? null : _mapper.Map<CategoryDto>(c);
    }

    public async Task<int> GetArticleCountAsync(string id)
    {
        var c = await _repo.GetByIdAsync(id);
        return c?.ArticleCount ?? 0;
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request)
    {
        var category = Category.Create(request.Name, request.Description);
        await _repo.CreateAsync(category);
        await _cache.RemoveAsync(AppConstants.RedisKeys.CategoryCache);
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> UpdateAsync(string id, CreateCategoryRequest request)
    {
        var c = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("分类不存在");
        c.Update(request.Name, request.Description);
        await _repo.UpdateAsync(id, c);
        await _cache.RemoveAsync(AppConstants.RedisKeys.CategoryCache);
        return _mapper.Map<CategoryDto>(c);
    }

    public async Task DeleteAsync(string id)
    {
        await _repo.DeleteAsync(id);
        await _cache.RemoveAsync(AppConstants.RedisKeys.CategoryCache);
    }
}

using AutoMapper;
using Blog.Application.Services.Interfaces;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Domain.ValueObjects;
using Blog.Infrastructure.Services.Interfaces;
using Blog.Shared.Constants;
using Blog.Shared.DTOs;
using Blog.Shared.Requests;

namespace Blog.Application.Services;

/// <summary>
/// 关于页面服务
/// </summary>
public class AboutService : IAboutService
{
    private readonly IAboutRepository _repo;
    private readonly IMapper _mapper;
    private readonly IRedisCacheService _cache;

    public AboutService(IAboutRepository repo, IMapper mapper, IRedisCacheService cache)
    { _repo = repo; _mapper = mapper; _cache = cache; }

    public async Task<AboutDto?> GetAsync()
    {
        var cached = await _cache.GetAsync<AboutDto>(AppConstants.RedisKeys.AboutCache);
        if (cached != null) return cached;
        var a = await _repo.GetAsync();
        if (a == null) return null;
        var dto = _mapper.Map<AboutDto>(a);
        await _cache.SetAsync(AppConstants.RedisKeys.AboutCache, dto, TimeSpan.FromHours(1));
        return dto;
    }

    public async Task<AboutDto> SaveAsync(SaveAboutRequest request)
    {
        var skills = request.Skills.Select(s => new SkillInfo(s.Name, s.Level, s.Category)).ToList();
        var timeline = request.Timeline.Select(t => new TimelineEntry(t.Year, t.Title, t.Description)).ToList();

        var existing = await _repo.GetAsync();
        if (existing != null)
        {
            existing.Update(request.Name, request.Avatar, request.Title, request.Bio,
                request.TechStack, request.Github, request.Email, request.Website, request.Location,
                skills, timeline);
            await _repo.UpdateAsync(existing);
        }
        else
        {
            var about = About.Create(request.Name, request.Avatar, request.Title, request.Bio,
                request.TechStack, request.Github, request.Email, request.Website, request.Location,
                skills, timeline);
            await _repo.CreateAsync(about);
            existing = about;
        }

        var dto = _mapper.Map<AboutDto>(existing);
        await _cache.SetAsync(AppConstants.RedisKeys.AboutCache, dto, TimeSpan.FromHours(1));
        return dto;
    }
}

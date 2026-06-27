using AutoMapper;
using Blog.Application.Services.Interfaces;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Shared.DTOs;

namespace Blog.Application.Services;

/// <summary>
/// 碎碎念服务
/// </summary>
public class MessageService : IMessageService
{
    private readonly IMessageRepository _repo;
    private readonly IMapper _mapper;

    public MessageService(IMessageRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

    public async Task<List<MessageDto>> GetAllAsync(int page = 1, int pageSize = 20)
        => _mapper.Map<List<MessageDto>>(await _repo.GetAllAsync(page, pageSize));

    public async Task<MessageDto> CreateAsync(string content, string? mood = null, List<string>? images = null)
    {
        var msg = Message.Create(content, mood, images);
        await _repo.CreateAsync(msg);
        return _mapper.Map<MessageDto>(msg);
    }

    public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);
}

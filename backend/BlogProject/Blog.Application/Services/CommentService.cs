using AutoMapper;
using Blog.Application.Services.Interfaces;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Hubs;
using Blog.Shared.DTOs;
using Blog.Shared.Requests;

namespace Blog.Application.Services;

/// <summary>
/// 评论服务
/// </summary>
public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepo;
    private readonly IArticleRepository _articleRepo;
    private readonly IHubNotificationService _hub;
    private readonly IMapper _mapper;

    public CommentService(ICommentRepository commentRepo, IArticleRepository articleRepo,
        IHubNotificationService hub, IMapper mapper)
    { _commentRepo = commentRepo; _articleRepo = articleRepo; _hub = hub; _mapper = mapper; }

    public async Task<List<CommentDto>> GetByArticleIdAsync(string articleId)
        => _mapper.Map<List<CommentDto>>(await _commentRepo.GetByArticleIdAsync(articleId));

    public async Task<CommentDto> CreateAsync(CreateCommentRequest request)
    {
        // 使用领域工厂方法创建评论
        var comment = Comment.Create(request.ArticleId, request.Author, request.Content, request.Avatar);
        await _commentRepo.CreateAsync(comment);

        // 同步更新文章评论计数
        var count = (await _commentRepo.GetByArticleIdAsync(request.ArticleId)).Count;
        var article = await _articleRepo.GetByIdAsync(request.ArticleId);
        if (article != null) { article.UpdateCommentsCount(count); await _articleRepo.UpdateAsync(article.Id, article); }

        var dto = _mapper.Map<CommentDto>(comment);
        await _hub.NotifyNewCommentAsync(dto);
        return dto;
    }

    public async Task DeleteAsync(string id) => await _commentRepo.DeleteAsync(id);
}

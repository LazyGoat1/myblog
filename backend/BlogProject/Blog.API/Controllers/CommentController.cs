using Blog.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _service;
    public CommentsController(ICommentService service) => _service = service;

    /// <summary>获取指定文章的所有评论（按时间倒序）</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<CommentDto>>>> GetComments([FromQuery] string articleId)
        => Ok(ApiResponse<List<CommentDto>>.Ok(await _service.GetByArticleIdAsync(articleId)));

    /// <summary>发表评论（限流：每分钟最多10条）</summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<CommentDto>>> PostComment([FromBody] CreateCommentRequest request)
    {
        var comment = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetComments), new { articleId = request.ArticleId },
            ApiResponse<CommentDto>.Ok(comment, "评论发表成功"));
    }
}

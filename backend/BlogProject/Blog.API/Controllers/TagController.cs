using Blog.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly ITagService _service;
    public TagsController(ITagService service) => _service = service;

    /// <summary>获取所有标签列表</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TagDto>>>> GetAll()
        => Ok(ApiResponse<List<TagDto>>.Ok(await _service.GetAllAsync()));

    /// <summary>根据 ID 获取标签详情</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TagDto>>> GetById(string id)
    {
        var t = await _service.GetByIdAsync(id);
        return t == null ? NotFound(ApiResponse<TagDto>.Fail("标签不存在")) : Ok(ApiResponse<TagDto>.Ok(t));
    }

    /// <summary>获取标签下的文章数量</summary>
    [HttpGet("{id}/count")]
    public async Task<ActionResult<ApiResponse<int>>> GetArticleCount(string id)
        => Ok(ApiResponse<int>.Ok(await _service.GetArticleCountAsync(id)));
}

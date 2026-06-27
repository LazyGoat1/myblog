using Blog.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;
    public CategoriesController(ICategoryService service) => _service = service;

    /// <summary>获取所有分类列表</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<CategoryDto>>>> GetAll()
        => Ok(ApiResponse<List<CategoryDto>>.Ok(await _service.GetAllAsync()));

    /// <summary>根据 ID 获取分类详情</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> GetById(string id)
    {
        var cat = await _service.GetByIdAsync(id);
        return cat == null ? NotFound(ApiResponse<CategoryDto>.Fail("分类不存在")) : Ok(ApiResponse<CategoryDto>.Ok(cat));
    }

    /// <summary>获取分类下的文章数量</summary>
    [HttpGet("{id}/count")]
    public async Task<ActionResult<ApiResponse<int>>> GetArticleCount(string id)
        => Ok(ApiResponse<int>.Ok(await _service.GetArticleCountAsync(id)));
}

using Blog.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AboutController : ControllerBase
{
    private readonly IAboutService _service;
    public AboutController(IAboutService service) => _service = service;

    /// <summary>获取"关于我"信息（带 Redis 缓存）</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<AboutDto>>> Get()
    {
        var about = await _service.GetAsync();
        return about == null
            ? NotFound(ApiResponse<AboutDto>.Fail("关于信息尚未配置"))
            : Ok(ApiResponse<AboutDto>.Ok(about));
    }
}

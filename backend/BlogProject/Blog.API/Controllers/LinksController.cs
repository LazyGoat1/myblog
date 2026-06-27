using Blog.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class LinksController : ControllerBase
{
    private readonly IFriendLinkService _service;
    public LinksController(IFriendLinkService service) => _service = service;

    /// <summary>获取所有友链列表</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<FriendLinkDto>>>> GetAll()
        => Ok(ApiResponse<List<FriendLinkDto>>.Ok(await _service.GetAllAsync()));
}

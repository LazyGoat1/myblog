using Blog.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _service;
    public MessagesController(IMessageService service) => _service = service;

    /// <summary>获取碎碎念列表（分页）</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<MessageDto>>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => Ok(ApiResponse<List<MessageDto>>.Ok(await _service.GetAllAsync(page, pageSize)));
}

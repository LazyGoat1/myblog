using Blog.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers;

/// <summary>
/// 站点配置
/// </summary>
[ApiController]
[Route("api/site/config")]
public class SiteConfigController : ControllerBase
{
    private readonly ISiteConfigService _service;

    public SiteConfigController(ISiteConfigService service) => _service = service;

    /// <summary>
    /// 获取全部站点配置（公开，无需认证）
    /// 前端启动时调用此接口获取动态配置：
    /// 站点名称、Logo、背景图、头像、主题色、导航菜单、页脚信息等
    /// 返回 Key-Value 字典，前端直接根据 key 使用
    /// </summary>
    [HttpGet("config")]
    public async Task<ActionResult<ApiResponse<Dictionary<string, string>>>> GetConfig()
    {
        var config = await _service.GetAllAsync();
        return Ok(ApiResponse<Dictionary<string, string>>.Ok(config));
    }

    /// <summary>
    /// 按分组获取配置（管理员）
    /// </summary>
    [Authorize(Policy = AppConstants.Policies.RequireAdmin)]
    [HttpGet("admin/config/{group}")]
    public async Task<ActionResult<ApiResponse<List<SiteConfigDto>>>> GetByGroup(string group)
    {
        var list = await _service.GetByGroupAsync(group);
        return Ok(ApiResponse<List<SiteConfigDto>>.Ok(list));
    }

    /// <summary>管理员批量保存配置</summary>
    [Authorize(Policy = AppConstants.Policies.RequireAdmin)]
    [HttpPost("admin/config")]
    public async Task<ActionResult<ApiResponse>> SaveConfig([FromBody] List<SiteConfigDto> configs)
    {
        await _service.SaveAsync(configs);
        return Ok(ApiResponse.Ok("配置保存成功，缓存已刷新"));
    }

    /// <summary>重置配置为默认值（删除旧数据重建）</summary>
    [Authorize(Policy = AppConstants.Policies.RequireAdmin)]
    [HttpDelete("admin/reset")]
    public async Task<ActionResult<ApiResponse>> ResetConfig()
    {
        await _service.ResetDefaultsAsync();
        return Ok(ApiResponse.Ok("配置已重置为默认值"));
    }
}

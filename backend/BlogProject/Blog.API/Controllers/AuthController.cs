using Blog.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// 用户登录 - 使用用户名密码换取 JWT Token
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        try
        {
            var result = await _userService.LoginAsync(request);
            return Ok(ApiResponse<LoginResponse>.Ok(result, "登录成功"));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ApiResponse<LoginResponse>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// 用户注册
    /// </summary>
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var user = await _userService.RegisterAsync(request);
            return CreatedAtAction(nameof(GetProfile), ApiResponse<UserDto>.Ok(user, "注册成功"));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ApiResponse<UserDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// 刷新访问令牌 - 使用 RefreshToken 换取新的 Token 对
    /// </summary>
    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        try
        {
            var result = await _userService.RefreshTokenAsync(request.RefreshToken);
            return Ok(ApiResponse<LoginResponse>.Ok(result));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ApiResponse<LoginResponse>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// 获取当前登录用户的个人信息（需要 JWT 认证）
    /// </summary>
    [Authorize]
    [HttpGet("profile")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetProfile()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null) return Unauthorized(ApiResponse<UserDto>.Fail("无效的 Token"));

        var user = await _userService.GetByIdAsync(long.Parse(userIdClaim));
        if (user == null) return NotFound(ApiResponse<UserDto>.Fail("用户不存在"));

        return Ok(ApiResponse<UserDto>.Ok(user));
    }

    /// <summary>修改密码（需要登录）</summary>
    [Authorize]
    [HttpPost("change-password")]
    public async Task<ActionResult<ApiResponse>> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        try
        {
            var userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            await _userService.ChangePasswordAsync(userId, request.OldPassword, request.NewPassword);
            return Ok(ApiResponse.Ok("密码修改成功"));
        }
        catch (UnauthorizedAccessException ex)
        { return BadRequest(ApiResponse.Fail(ex.Message)); }
    }

    /// <summary>
    /// 用户登出 - 将当前 Token 加入黑名单，同时拉黑 RefreshToken
    /// </summary>
    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse>> Logout()
    {
        var token = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        await _userService.LogoutAsync(token);
        return Ok(ApiResponse.Ok("已成功登出"));
    }
}

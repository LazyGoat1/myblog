using Blog.Shared.DTOs;
using Blog.Shared.Requests;

namespace Blog.Application.Services.Interfaces;

/// <summary>
/// 用户认证服务接口
/// </summary>
public interface IUserService
{
    /// <summary>用户登录 - 验证凭据并生成 JWT Token 对</summary>
    Task<LoginResponse> LoginAsync(LoginRequest request);

    /// <summary>用户注册 - BCrypt 加密密码后存入 MySQL</summary>
    Task<UserDto> RegisterAsync(RegisterRequest request);

    /// <summary>刷新 Token - 使用 RefreshToken 换新的 Token 对</summary>
    Task<LoginResponse> RefreshTokenAsync(string refreshToken);

    /// <summary>根据 ID 获取用户信息</summary>
    Task<UserDto?> GetByIdAsync(long id);

    /// <summary>修改密码 - 验证旧密码后更新为新密码</summary>
    Task ChangePasswordAsync(long userId, string oldPassword, string newPassword);

    /// <summary>用户登出 - 将 Token 加入 Redis 黑名单</summary>
    Task LogoutAsync(string accessToken);
}

using Blog.Shared.DTOs;

namespace Blog.Shared.Requests;

/// <summary>登录请求</summary>
public class LoginRequest
{
    /// <summary>用户名</summary>
    public string Username { get; set; } = string.Empty;
    /// <summary>密码（明文，服务端 BCrypt 验证）</summary>
    public string Password { get; set; } = string.Empty;
}

/// <summary>注册请求</summary>
public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    /// <summary>昵称（可选，默认使用用户名）</summary>
    public string Nickname { get; set; } = string.Empty;
}

/// <summary>刷新 Token 请求</summary>
public class RefreshTokenRequest
{
    /// <summary>之前获取的 RefreshToken</summary>
    public string RefreshToken { get; set; } = string.Empty;
}

/// <summary>修改密码请求</summary>
public class ChangePasswordRequest
{
    /// <summary>旧密码</summary>
    public string OldPassword { get; set; } = string.Empty;
    /// <summary>新密码（至少6位）</summary>
    public string NewPassword { get; set; } = string.Empty;
}

/// <summary>登录成功响应</summary>
public class LoginResponse
{
    /// <summary>JWT 访问令牌（有效期1小时）</summary>
    public string AccessToken { get; set; } = string.Empty;
    /// <summary>JWT 刷新令牌（有效期7天）</summary>
    public string RefreshToken { get; set; } = string.Empty;
    /// <summary>AccessToken 过期时间</summary>
    public DateTime ExpiresAt { get; set; }
    /// <summary>登录用户信息</summary>
    public UserDto User { get; set; } = new();
}

namespace Blog.Infrastructure.Services.Interfaces;

/// <summary>
/// JWT Token 服务接口
/// 负责生成和验证访问令牌（AccessToken）和刷新令牌（RefreshToken）
/// AccessToken: 有效期1小时，用于API鉴权
/// RefreshToken: 有效期7天，用于在AccessToken过期后无感刷新
/// </summary>
public interface IJwtTokenService
{
    /// <summary>生成 Token 对</summary>
    /// <param name="userId">用户ID</param>
    /// <param name="username">用户名</param>
    /// <param name="role">角色</param>
    /// <returns>(accessToken, refreshToken, expiresAt)</returns>
    (string accessToken, string refreshToken, DateTime expiresAt) GenerateTokens(long userId, string username, string role);

    /// <summary>验证 AccessToken，返回用户ID；无效返回null</summary>
    long? ValidateAccessToken(string token);

    /// <summary>验证 RefreshToken，返回用户ID；无效返回null</summary>
    long? ValidateRefreshToken(string token);
}

using AutoMapper;
using Blog.Application.Services.Interfaces;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Services.Interfaces;
using Blog.Shared.DTOs;
using Blog.Shared.Requests;

namespace Blog.Application.Services;

/// <summary>
/// 用户认证服务
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepo;
    private readonly IJwtTokenService _jwt;
    private readonly IRedisCacheService _cache;
    private readonly IMapper _mapper;

    public UserService(IUserRepository userRepo, IJwtTokenService jwt, IRedisCacheService cache, IMapper mapper)
    { _userRepo = userRepo; _jwt = jwt; _cache = cache; _mapper = mapper; }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepo.GetByUsernameAsync(request.Username);
        if (user == null) throw new UnauthorizedAccessException("用户名或密码错误");

        if (string.IsNullOrEmpty(request.Password) || string.IsNullOrEmpty(user.PasswordHash))
            throw new UnauthorizedAccessException("用户名或密码错误");

        if (!user.VerifyPassword(request.Password))
            throw new UnauthorizedAccessException("用户名或密码错误");
        if (!user.IsActive)
            throw new UnauthorizedAccessException("账户已被禁用");

        user.RecordLogin();
        await _userRepo.UpdateAsync(user);

        var (access, refresh, expires) = _jwt.GenerateTokens(user.Id, user.Username, user.Role);
        return new LoginResponse { AccessToken = access, RefreshToken = refresh, ExpiresAt = expires, User = _mapper.Map<UserDto>(user) };
    }

    public async Task<UserDto> RegisterAsync(RegisterRequest request)
    {
        var exist = await _userRepo.GetByUsernameAsync(request.Username);
        if (exist != null) throw new InvalidOperationException("用户名已被注册");
        var emailExist = await _userRepo.GetByEmailAsync(request.Email);
        if (emailExist != null) throw new InvalidOperationException("邮箱已被注册");

        var user = User.Register(request.Username, request.Password, request.Email, request.Nickname);
        await _userRepo.CreateAsync(user);
        return _mapper.Map<UserDto>(user);
    }

    public async Task<LoginResponse> RefreshTokenAsync(string refreshToken)
    {
        var uid = _jwt.ValidateRefreshToken(refreshToken) ?? throw new UnauthorizedAccessException("无效的刷新令牌");
        var user = await _userRepo.GetByIdAsync(uid) ?? throw new UnauthorizedAccessException("用户不存在");
        var (access, newRefresh, expires) = _jwt.GenerateTokens(user.Id, user.Username, user.Role);
        return new LoginResponse { AccessToken = access, RefreshToken = newRefresh, ExpiresAt = expires, User = _mapper.Map<UserDto>(user) };
    }

    public async Task<UserDto?> GetByIdAsync(long id)
    {
        var u = await _userRepo.GetByIdAsync(id);
        return u == null ? null : _mapper.Map<UserDto>(u);
    }

    /// <summary>修改密码</summary>
    public async Task ChangePasswordAsync(long userId, string oldPassword, string newPassword)
    {
        var user = await _userRepo.GetByIdAsync(userId) ?? throw new UnauthorizedAccessException("用户不存在");
        if (!user.VerifyPassword(oldPassword)) throw new UnauthorizedAccessException("旧密码不正确");
        user.ChangePassword(newPassword);
        await _userRepo.UpdateAsync(user);
    }

    /// <summary>登出 - Token 加入 Redis 黑名单</summary>
    public async Task LogoutAsync(string accessToken) => await _cache.AddToBlacklistAsync(accessToken, TimeSpan.FromHours(1));
}

using SqlSugar;

namespace Blog.Domain.Entities;

/// <summary>
/// 用户聚合根 - SqlSugar/MySQL 持久化，充血模型
/// 表名: sys_user
/// </summary>
[SugarTable("sys_user")]
public class User
{
    /// <summary>
    /// 主键，自增
    /// </summary>
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; private set; }

    /// <summary>
    /// 登录用户名（领域不变量：3-50 字符）
    /// </summary>
    public string Username { get; private set; } = string.Empty;

    /// <summary>
    /// BCrypt 加密密码哈希
    /// </summary>
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>
    /// 电子邮箱
    /// </summary>
    public string Email { get; private set; } = string.Empty;

    /// <summary>
    /// 显示昵称
    /// </summary>
    public string Nickname { get; private set; } = string.Empty;

    /// <summary>
    /// 头像 URL
    /// </summary>
    public string Avatar { get; private set; } = string.Empty;

    /// <summary>
    /// 角色：Admin / User
    /// </summary>
    public string Role { get; private set; } = "User";

    /// <summary>
    /// 账户是否启用
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// 注册时间
    /// </summary>
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    /// <summary>
    /// 最后登录时间（可为空，新用户尚未登录）
    /// </summary>
    [SugarColumn(IsNullable = true)]
    public DateTime? LastLoginAt { get; private set; }

    public User() { }

    /// <summary>
    /// 注册新用户（工厂方法）
    /// 自动对密码进行 BCrypt 加密
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="plainPassword">明文密码</param>
    /// <param name="email">邮箱</param>
    /// <param name="nickname">昵称（可选，默认使用用户名）</param>
    /// <exception cref="ArgumentException">参数无效时抛出</exception>
    public static User Register(string username, string plainPassword, string email, string? nickname = null)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Length < 3 || username.Length > 50)
            throw new ArgumentException("用户名必须在 3-50 个字符之间", nameof(username));
        if (string.IsNullOrWhiteSpace(plainPassword) || plainPassword.Length < 6)
            throw new ArgumentException("密码至少 6 个字符", nameof(plainPassword));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("邮箱不能为空", nameof(email));

        return new User
        {
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(plainPassword),
            Email = email,
            Nickname = string.IsNullOrWhiteSpace(nickname) ? username : nickname,
            Role = "User",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// 验证密码
    /// </summary>
    /// <param name="plainPassword">明文密码</param>
    /// <returns>密码是否正确</returns>
    public bool VerifyPassword(string plainPassword)
    {
        return BCrypt.Net.BCrypt.Verify(plainPassword, PasswordHash);
    }

    /// <summary>
    /// 修改密码
    /// </summary>
    public void ChangePassword(string newPlainPassword)
    {
        if (string.IsNullOrWhiteSpace(newPlainPassword) || newPlainPassword.Length < 6)
            throw new ArgumentException("新密码至少 6 个字符", nameof(newPlainPassword));

        PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPlainPassword);
    }

    /// <summary>
    /// 更新最后登录时间
    /// </summary>
    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }

    /// <summary>
    /// 禁用账户
    /// </summary>
    public void Disable()
    {
        IsActive = false;
    }

    /// <summary>
    /// 启用账户
    /// </summary>
    public void Enable()
    {
        IsActive = true;
    }

    /// <summary>
    /// 更新个人资料
    /// </summary>
    public void UpdateProfile(string email, string nickname, string avatar)
    {
        Email = email;
        Nickname = nickname ?? Username;
        Avatar = avatar ?? "";
    }
}

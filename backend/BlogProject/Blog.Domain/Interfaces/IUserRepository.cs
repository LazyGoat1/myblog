using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

/// <summary>
/// 用户仓储接口 - 定义用户认证数据访问契约
/// 由 Infrastructure 层的 UserRepository (SqlSugar/MySQL) 实现
/// </summary>
public interface IUserRepository
{
    /// <summary>根据 ID 查询用户</summary>
    Task<User?> GetByIdAsync(long id);

    /// <summary>根据用户名查询用户</summary>
    Task<User?> GetByUsernameAsync(string username);

    /// <summary>根据邮箱查询用户</summary>
    Task<User?> GetByEmailAsync(string email);

    /// <summary>创建新用户</summary>
    Task<User> CreateAsync(User user);

    /// <summary>更新用户信息</summary>
    Task UpdateAsync(User user);

    /// <summary>更新最后登录时间</summary>
    Task UpdateLastLoginAsync(long id);
}

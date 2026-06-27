using SqlSugar;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Data;

namespace Blog.Infrastructure.Repositories;

/// <summary>
/// 用户仓储实现 - SqlSugar/MySQL
/// 操作 sys_user 表，用于认证和用户管理
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly SqlSugarClient _db;

    /// <summary>构造函数 - 获取 SqlSugar 客户端</summary>
    public UserRepository(SqlSugarContext ctx) => _db = ctx.Client;

    /// <summary>根据 ID 查询用户</summary>
    public async Task<User?> GetByIdAsync(long id)
        => await _db.Queryable<User>().FirstAsync(u => u.Id == id);

    /// <summary>根据用户名查询用户</summary>
    public async Task<User?> GetByUsernameAsync(string username)
        => await _db.Queryable<User>().FirstAsync(u => u.Username == username);

    /// <summary>根据邮箱查询用户</summary>
    public async Task<User?> GetByEmailAsync(string email)
        => await _db.Queryable<User>().FirstAsync(u => u.Email == email);

    /// <summary>创建新用户</summary>
    public async Task<User> CreateAsync(User user)
    { await _db.Insertable(user).ExecuteCommandAsync(); return user; }

    /// <summary>更新用户信息</summary>
    public async Task UpdateAsync(User user)
        => await _db.Updateable(user).ExecuteCommandAsync();

    /// <summary>更新最后登录时间（已由 User.RecordLogin() 领域方法处理）</summary>
    public async Task UpdateLastLoginAsync(long id)
        => await _db.Updateable<User>()
            .SetColumns(u => new User { /* 通过 UpdateAsync 间接更新 */ })
            .Where(u => u.Id == id).ExecuteCommandAsync();
}

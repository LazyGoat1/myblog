using SqlSugar;
using Blog.Domain.Entities;

namespace Blog.Infrastructure.Data;

/// <summary>
/// SqlSugar 数据库上下文 — MySQL 关系型数据
/// 双数据库架构：MongoDB 管博客内容，MySQL 管用户认证
/// 首次启动自动建表 + 种子管理员（admin/admin123）
/// </summary>
public class SqlSugarContext
{
    public SqlSugarClient Client { get; }

    public SqlSugarContext(string connectionString)
    {
        Client = new SqlSugarClient(new ConnectionConfig
        {
            ConnectionString = connectionString,
            DbType = DbType.MySql,
            IsAutoCloseConnection = true,   // 操作完自动释放连接
            InitKeyType = InitKeyType.Attribute // 使用 [SugarColumn] 标注主键
        });
    }

    /// <summary>初始化数据库：建库 → 建表 → 种子数据（幂等）</summary>
    public void InitializeDatabase()
    {
        Client.DbMaintenance.CreateDatabase();
        Client.CodeFirst.InitTables(typeof(User));

        var exists = Client.Queryable<User>().Any(u => u.Username == "admin");
        if (!exists)
        {
            var admin = User.Register("admin", "root@LETHE", "admin@blog.com", "管理员");
            typeof(User).GetProperty("Role")?.SetValue(admin, "Admin");
            Client.Insertable(admin).ExecuteCommand();
        }
    }
}

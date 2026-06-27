using MongoDB.Driver;
using Blog.Domain.Entities;
using TagEntity = Blog.Domain.Entities.Tag;

namespace Blog.Infrastructure.Data;

/// <summary>
/// MongoDB 数据库上下文
/// 管理所有 MongoDB 集合的访问，包括：
/// - 博客内容：articles, categories, tags, comments
/// - 页面配置：about, friend_links, messages
/// - 系统日志：system_logs
/// </summary>
public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    /// <summary>
    /// 构造函数：创建 MongoDB 连接并获取数据库引用
    /// </summary>
    /// <param name="connectionString">MongoDB 连接字符串</param>
    /// <param name="databaseName">数据库名称</param>
    public MongoDbContext(string connectionString, string databaseName)
    {
        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
    }

    /// <summary>文章集合</summary>
    public IMongoCollection<Article> Articles => _database.GetCollection<Article>("articles");

    /// <summary>分类集合</summary>
    public IMongoCollection<Category> Categories => _database.GetCollection<Category>("categories");

    /// <summary>标签集合（使用别名避免与 MongoDB.Driver.Tag 冲突）</summary>
    public IMongoCollection<TagEntity> Tags => _database.GetCollection<TagEntity>("tags");

    /// <summary>评论集合</summary>
    public IMongoCollection<Comment> Comments => _database.GetCollection<Comment>("comments");

    /// <summary>关于信息集合（单例，仅一条记录）</summary>
    public IMongoCollection<About> About => _database.GetCollection<About>("about");

    /// <summary>友情链接集合</summary>
    public IMongoCollection<FriendLink> FriendLinks => _database.GetCollection<FriendLink>("friend_links");

    /// <summary>碎碎念集合</summary>
    public IMongoCollection<Message> Messages => _database.GetCollection<Message>("messages");

    /// <summary>系统日志集合</summary>
    public IMongoCollection<SystemLog> SystemLogs => _database.GetCollection<SystemLog>("system_logs");

    /// <summary>站点配置集合</summary>
    public IMongoCollection<SiteConfig> SiteConfigs => _database.GetCollection<SiteConfig>("site_configs");

    /// <summary>浏览记录集合</summary>
    public IMongoCollection<VisitLog> VisitLogs => _database.GetCollection<VisitLog>("visit_logs");

    /// <summary>塔罗占卜记录</summary>
    public IMongoCollection<TarotReading> TarotReadings => _database.GetCollection<TarotReading>("tarot_readings");
}

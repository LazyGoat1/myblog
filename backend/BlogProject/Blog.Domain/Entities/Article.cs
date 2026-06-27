using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Blog.Domain.Events;
using Blog.Domain.ValueObjects;

namespace Blog.Domain.Entities;

/// <summary>
/// 文章聚合根 - 博客的核心领域实体
/// 使用充血模型：通过领域方法修改状态，而非直接暴露 setter
/// </summary>
public class Article
{
    /// <summary>
    /// MongoDB 文档主键
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; private set; } = string.Empty;

    /// <summary>
    /// 文章标题（领域不变量：不能为空）
    /// </summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>
    /// URL 友好的 Slug 标识符
    /// </summary>
    public string Slug { get; private set; } = string.Empty;

    /// <summary>
    /// 文章摘要/摘录
    /// </summary>
    public string Excerpt { get; private set; } = string.Empty;

    /// <summary>
    /// Markdown 格式原始内容
    /// </summary>
    public string Content { get; private set; } = string.Empty;

    /// <summary>
    /// 由 Markdown 转换的安全 HTML 内容
    /// </summary>
    public string ContentHtml { get; private set; } = string.Empty;

    /// <summary>
    /// 封面图片 URL
    /// </summary>
    public string? Cover { get; private set; }

    /// <summary>
    /// 所属分类 ID
    /// </summary>
    public string CategoryId { get; private set; } = string.Empty;

    /// <summary>
    /// 关联的标签 ID 列表
    /// </summary>
    public List<string> TagIds { get; private set; } = new();

    /// <summary>
    /// 作者信息（值对象）
    /// </summary>
    public AuthorInfo Author { get; private set; } = null!;

    /// <summary>
    /// 创建时间（由领域设定，不可修改）
    /// </summary>
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    /// <summary>
    /// 浏览次数
    /// </summary>
    public int Views { get; private set; }

    /// <summary>
    /// 点赞数
    /// </summary>
    public int Likes { get; private set; }

    /// <summary>
    /// 评论总数（冗余字段，由评论服务同步更新）
    /// </summary>
    public int CommentsCount { get; private set; }

    /// <summary>
    /// 是否置顶
    /// </summary>
    public bool IsPinned { get; private set; }

    /// <summary>
    /// 是否为精选文章
    /// </summary>
    public bool IsFeatured { get; private set; }

    /// <summary>
    /// 是否已发布（false 为草稿状态）
    /// </summary>
    public bool IsPublished { get; private set; } = true;

    /// <summary>
    /// SEO 关键词
    /// </summary>
    public List<string> Keywords { get; private set; } = new();

    /// <summary>
    /// 领域事件集合（MongoDB 不持久化）
    /// </summary>
    [BsonIgnore]
    private readonly List<object> _domainEvents = new();

    /// <summary>
    /// 获取领域事件（只读）
    /// </summary>
    [BsonIgnore]
    public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// 热门判定（计算属性：浏览 >= 500）
    /// </summary>
    [BsonIgnore]
    public bool IsPopular => Views >= 500;

    /// <summary>
    /// 无参构造（MongoDB 反序列化专用）
    /// </summary>
    public Article() { }

    /// <summary>
    /// 创建新文章（工厂方法）
    /// 自动生成 Slug、设置时间戳、添加领域事件
    /// </summary>
    /// <param name="title">文章标题</param>
    /// <param name="content">Markdown 内容</param>
    /// <param name="contentHtml">转换后的 HTML</param>
    /// <param name="excerpt">摘要</param>
    /// <param name="categoryId">分类 ID</param>
    /// <param name="tagIds">标签 ID 列表</param>
    /// <param name="author">作者信息值对象</param>
    /// <param name="cover">封面 URL（可选）</param>
    /// <param name="isPinned">是否置顶</param>
    /// <param name="isFeatured">是否精选</param>
    /// <param name="keywords">SEO 关键词</param>
    /// <returns>新的文章聚合根</returns>
    public static Article Create(
        string title,
        string content,
        string contentHtml,
        string excerpt,
        string categoryId,
        List<string>? tagIds,
        AuthorInfo author,
        string? cover = null,
        bool isPinned = false,
        bool isFeatured = false,
        bool isPublished = true,
        List<string>? keywords = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("文章标题不能为空", nameof(title));
        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("文章内容不能为空", nameof(content));
        if (string.IsNullOrWhiteSpace(categoryId))
            throw new ArgumentException("文章分类不能为空", nameof(categoryId));

        var article = new Article
        {
            Title = title,
            Slug = ValueObjects.Slug.Create(title),
            Content = content,
            ContentHtml = contentHtml,
            Excerpt = string.IsNullOrWhiteSpace(excerpt) ? content[..Math.Min(200, content.Length)] : excerpt,
            CategoryId = categoryId,
            TagIds = tagIds ?? new List<string>(),
            Author = author ?? throw new ArgumentNullException(nameof(author)),
            Cover = cover,
            IsPinned = isPinned,
            IsFeatured = isFeatured,
            IsPublished = isPublished,
            Keywords = keywords ?? new List<string>(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        article._domainEvents.Add(new ArticleCreatedEvent
        {
            ArticleId = article.Id,
            Title = article.Title,
            Timestamp = article.CreatedAt
        });

        return article;
    }

    /// <summary>
    /// 更新文章基本信息
    /// </summary>
    public void Update(
        string title,
        string content,
        string contentHtml,
        string excerpt,
        string categoryId,
        List<string> tagIds,
        string? cover,
        bool isPinned,
        bool isFeatured,
        bool isPublished,
        List<string> keywords)
    {
        Title = title;
        Slug = ValueObjects.Slug.Create(title);
        Content = content;
        ContentHtml = contentHtml;
        Excerpt = excerpt;
        CategoryId = categoryId;
        TagIds = tagIds;
        Cover = cover;
        IsPinned = isPinned;
        IsFeatured = isFeatured;
        IsPublished = isPublished;
        Keywords = keywords;
        UpdatedAt = DateTime.UtcNow;

        _domainEvents.Add(new ArticleUpdatedEvent
        {
            ArticleId = Id,
            Title = Title,
            Timestamp = UpdatedAt
        });
    }

    /// <summary>
    /// 增加一次浏览次数
    /// </summary>
    public void IncrementViews() => Views++;

    /// <summary>
    /// 更新评论计数
    /// </summary>
    public void UpdateCommentsCount(int count) => CommentsCount = Math.Max(0, count);

    /// <summary>
    /// 是否已删除（软删除，进入回收站）
    /// </summary>
    public bool IsDeleted { get; private set; }

    /// <summary>
    /// 删除时间（进入回收站的时间）
    /// </summary>
    public DateTime? DeletedAt { get; private set; }

    /// <summary>
    /// 软删除 - 移入回收站（数据仍保留，可恢复）
    /// </summary>
    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        IsPublished = false;
    }

    /// <summary>
    /// 从回收站恢复
    /// </summary>
    public void Restore()
    {
        IsDeleted = false;
        DeletedAt = null;
        IsPublished = true;
    }

    /// <summary>
    /// 清除领域事件（事件分发后调用）
    /// </summary>
    public void ClearDomainEvents() => _domainEvents.Clear();
}

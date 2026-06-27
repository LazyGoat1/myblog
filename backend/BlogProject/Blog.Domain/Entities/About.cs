using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Blog.Domain.ValueObjects;

namespace Blog.Domain.Entities;

/// <summary>
/// "关于我"聚合根 - 单例模式（整个博客只存一条记录）
/// </summary>
public class About
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;
    public string Avatar { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Bio { get; private set; } = string.Empty;
    public List<string> TechStack { get; private set; } = new();
    public string Github { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Website { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public List<SkillInfo> Skills { get; private set; } = new();
    public List<TimelineEntry> Timeline { get; private set; } = new();
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    public About() { }

    /// <summary>
    /// 创建"关于我"信息（工厂方法）
    /// </summary>
    public static About Create(
        string name, string avatar, string title, string bio,
        List<string> techStack, string github, string email,
        string website, string location,
        List<SkillInfo> skills, List<TimelineEntry> timeline)
    {
        return new About
        {
            Name = name,
            Avatar = avatar,
            Title = title,
            Bio = bio,
            TechStack = techStack ?? new(),
            Github = github,
            Email = email,
            Website = website,
            Location = location,
            Skills = skills ?? new(),
            Timeline = timeline ?? new(),
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// 更新关于信息
    /// </summary>
    public void Update(
        string name, string avatar, string title, string bio,
        List<string> techStack, string github, string email,
        string website, string location,
        List<SkillInfo> skills, List<TimelineEntry> timeline)
    {
        Name = name; Avatar = avatar; Title = title; Bio = bio;
        TechStack = techStack ?? new();
        Github = github; Email = email; Website = website; Location = location;
        Skills = skills ?? new();
        Timeline = timeline ?? new();
        UpdatedAt = DateTime.UtcNow;
    }
}

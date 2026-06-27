namespace Blog.Shared.Requests;

/// <summary>保存"关于我"信息请求</summary>
public class SaveAboutRequest
{
    public string Name { get; set; } = string.Empty;
    public string Avatar { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public List<string> TechStack { get; set; } = new();
    public string Github { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public List<SkillRequest> Skills { get; set; } = new();
    public List<TimelineRequest> Timeline { get; set; } = new();
}

/// <summary>技能请求</summary>
public class SkillRequest
{
    public string Name { get; set; } = string.Empty;
    /// <summary>熟练度 0-100</summary>
    public int Level { get; set; }
    public string Category { get; set; } = string.Empty;
}

/// <summary>时间线请求</summary>
public class TimelineRequest
{
    public string Year { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

namespace Blog.Shared.DTOs;

/// <summary>"关于我"页面 DTO</summary>
public class AboutDto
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
    public List<SkillDto> Skills { get; set; } = new();
    public List<TimelineDto> Timeline { get; set; } = new();
}

/// <summary>技能 DTO</summary>
public class SkillDto
{
    public string Name { get; set; } = string.Empty;
    /// <summary>熟练度 0-100</summary>
    public int Level { get; set; }
    public string Category { get; set; } = string.Empty;
}

/// <summary>时间线 DTO</summary>
public class TimelineDto
{
    public string Year { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

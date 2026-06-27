namespace Blog.Shared.DTOs;

/// <summary>归档分组 DTO（按年）</summary>
public class ArchiveDto
{
    public int Year { get; set; }
    public List<ArchiveMonthDto> Months { get; set; } = new();
}

/// <summary>归档月份 DTO</summary>
public class ArchiveMonthDto
{
    public int Month { get; set; }
    public List<ArticleListDto> Articles { get; set; } = new();
}

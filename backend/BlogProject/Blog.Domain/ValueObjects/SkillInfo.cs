namespace Blog.Domain.ValueObjects;

/// <summary>
/// 技能项值对象 - 不可变
/// 表示个人技能及其熟练度
/// </summary>
public class SkillInfo
{
    public string Name { get; private set; } = string.Empty;
    public int Level { get; private set; }
    public string Category { get; private set; } = string.Empty;

    /// <summary>无参构造（MongoDB 反序列化专用）</summary>
    public SkillInfo() { }

    public SkillInfo(string name, int level, string category = "")
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("技能名称不能为空", nameof(name));
        if (level < 0 || level > 100) throw new ArgumentException("熟练度必须在 0-100 之间", nameof(level));
        Name = name; Level = level; Category = category ?? "";
    }
}

namespace Blog.Domain.ValueObjects;

/// <summary>
/// 作者信息值对象 - 不可变
/// 表示文章作者的基本信息，创建后不可修改
/// </summary>
public class AuthorInfo
{
    /// <summary>
    /// 作者名称
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// 作者头像 URL
    /// </summary>
    public string Avatar { get; private set; } = string.Empty;

    /// <summary>
    /// 个人简介
    /// </summary>
    public string Bio { get; private set; } = string.Empty;

    /// <summary>
    /// GitHub 主页地址
    /// </summary>
    public string Github { get; private set; } = string.Empty;

    /// <summary>
    /// 联系邮箱
    /// </summary>
    public string Email { get; private set; } = string.Empty;

    /// <summary>
    /// 无参构造（MongoDB 反序列化专用）
    /// </summary>
    public AuthorInfo() { }

    /// <summary>
    /// 创建作者信息值对象
    /// </summary>
    /// <param name="name">作者名称（必填）</param>
    /// <param name="avatar">头像 URL</param>
    /// <param name="bio">个人简介</param>
    /// <param name="github">GitHub 主页</param>
    /// <param name="email">邮箱</param>
    public AuthorInfo(string name, string avatar = "", string bio = "", string github = "", string email = "")
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Avatar = avatar ?? "";
        Bio = bio ?? "";
        Github = github ?? "";
        Email = email ?? "";
    }
}

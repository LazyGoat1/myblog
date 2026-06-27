using Blog.Domain.Entities;

namespace Blog.Domain.Interfaces;

/// <summary>
/// 关于信息仓储接口 - 单例模式，整个博客只存一条记录
/// </summary>
public interface IAboutRepository
{
    /// <summary>获取关于信息，未配置时返回 null</summary>
    Task<About?> GetAsync();

    /// <summary>首次创建关于信息</summary>
    Task<About> CreateAsync(About about);

    /// <summary>更新已有的关于信息</summary>
    Task UpdateAsync(About about);
}

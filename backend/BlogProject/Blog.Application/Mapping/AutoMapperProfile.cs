using AutoMapper;
using Blog.Domain.Entities;
using Blog.Domain.ValueObjects;
using Blog.Shared.DTOs;

namespace Blog.Application.Mapping;

/// <summary>
/// AutoMapper 对象映射配置
/// 定义领域实体与 DTO 之间的转换规则
/// 使用 Ignore() 跳过需要额外查询填充的导航属性（如 CategoryName、TagNames）
/// </summary>
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // ===== 文章映射 =====
        // Article → ArticleDto（详情，含完整内容和HTML）
        CreateMap<Article, ArticleDto>()
            .ForMember(d => d.CategoryName, opt => opt.Ignore())  // 需额外查询填充
            .ForMember(d => d.TagNames, opt => opt.Ignore())       // 需额外查询填充
            .ForMember(d => d.ContentHtml, opt => opt.MapFrom(s => s.ContentHtml));

        // Article → ArticleListDto（列表）
        CreateMap<Article, ArticleListDto>()
            .ForMember(d => d.CategoryName, opt => opt.Ignore())
            .ForMember(d => d.TagNames, opt => opt.Ignore());

        // ArticleDto → ArticleListDto（SignalR 通知用）
        CreateMap<ArticleDto, ArticleListDto>();

        // ===== 分类/标签/评论映射 =====
        CreateMap<Category, CategoryDto>();
        CreateMap<Tag, TagDto>();
        CreateMap<Comment, CommentDto>();

        // ===== 关于页面映射 =====
        CreateMap<About, AboutDto>();
        CreateMap<SkillInfo, SkillDto>();
        CreateMap<TimelineEntry, TimelineDto>();

        // ===== 友链/碎碎念映射 =====
        CreateMap<FriendLink, FriendLinkDto>();
        CreateMap<Message, MessageDto>();

        // ===== 用户/日志/配置映射 =====
        CreateMap<User, UserDto>();
        CreateMap<SystemLog, SystemLogDto>();
        CreateMap<SiteConfig, SiteConfigDto>();
    }
}

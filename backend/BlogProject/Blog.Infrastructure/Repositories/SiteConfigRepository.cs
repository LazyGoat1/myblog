using MongoDB.Driver;
using Blog.Domain.Entities;
using Blog.Domain.Interfaces;
using Blog.Infrastructure.Data;

namespace Blog.Infrastructure.Repositories;

/// <summary>
/// 站点配置仓储实现 - MongoDB Key-Value 字典表
/// - 首次启动自动插入 30+ 默认配置项
/// - 按分组+排序权重读取
/// - 保存时按 Key 去重（存在则更新值，不存在则插入）
/// </summary>
public class SiteConfigRepository : ISiteConfigRepository
{
    private readonly IMongoCollection<SiteConfig> _col;
    public SiteConfigRepository(MongoDbContext ctx) => _col = ctx.SiteConfigs;

    public async Task<List<SiteConfig>> GetAllAsync()
        => await _col.Find(_ => true).SortBy(c => c.Group).ThenBy(c => c.SortOrder).ToListAsync();

    public async Task<List<SiteConfig>> GetByGroupAsync(string group)
        => await _col.Find(c => c.Group == group).SortBy(c => c.SortOrder).ToListAsync();

    public async Task<SiteConfig?> GetByKeyAsync(string key)
        => await _col.Find(c => c.Key == key).FirstOrDefaultAsync();

    /// <summary>按 Key 保存，已存在则更新字段，不存在则新增</summary>
    public async Task SaveAsync(SiteConfig config)
    {
        var existing = await _col.Find(c => c.Key == config.Key).FirstOrDefaultAsync();
        if (existing != null)
        {
            // 保留原 _id，只更新值
            config.Id = existing.Id;
            await _col.ReplaceOneAsync(c => c.Key == config.Key, config);
        }
        else
            await _col.InsertOneAsync(config);
    }

    public async Task SaveManyAsync(List<SiteConfig> configs)
    { foreach (var c in configs) await SaveAsync(c); }

    /// <summary>强制重置：删光 + 重建默认</summary>
    public async Task ResetDefaultsAsync()
    {
        await _col.DeleteManyAsync(_ => true);
        await InitializeDefaultsAsync();
    }

    /// <summary>首次启动时初始化默认配置（幂等：已有数据则跳过）</summary>
    public async Task InitializeDefaultsAsync()
    {
        var count = await _col.CountDocumentsAsync(_ => true);
        if (count > 0) return;

        var defaults = new List<SiteConfig>
        {
            // 个人信息
            SiteConfig.Create("profile_name", "小赵同学", "profile", "博主名称", "string", 1),
            SiteConfig.Create("profile_avatar", "", "profile", "头像URL", "url", 2),
            SiteConfig.Create("profile_title", "全栈开发者 · 技术博主", "profile", "标语", "string", 3),
            SiteConfig.Create("profile_bio", "热爱技术，喜欢分享，记录成长的点滴。", "profile", "简介", "string", 4),
            SiteConfig.Create("profile_github", "https://github.com/lazycoat1", "profile", "GitHub", "url", 5),
            SiteConfig.Create("profile_email", "admin@blog.com", "profile", "邮箱", "string", 6),
            SiteConfig.Create("profile_location", "北京 · 中国", "profile", "位置", "string", 7),
            // 通用
            SiteConfig.Create("site_name", "小赵同学的技术博客", "general", "站点名称", "string", 1),
            SiteConfig.Create("site_description", "专注于技术分享与生活记录的个人博客", "general", "站点描述", "string", 2),
            SiteConfig.Create("site_logo", "", "general", "Logo URL", "url", 3),
            SiteConfig.Create("site_favicon", "/favicon.svg", "general", "浏览器图标", "url", 4),
            SiteConfig.Create("site_language", "zh-CN", "general", "语言", "string", 5),
            SiteConfig.Create("site_keywords", "技术,编程,博客", "seo", "SEO关键词", "string", 1),
            // 首页
            SiteConfig.Create("hero_title", "小赵同学的技术博客", "hero", "首页大标题", "string", 1),
            SiteConfig.Create("hero_subtitle", "随便坐坐，看看我写的字 —— 些许技术、心得、生活日常和胡思乱想。", "hero", "副标题", "string", 2),
            SiteConfig.Create("hero_background", "", "hero", "背景图URL", "url", 3),
            // 外观
            SiteConfig.Create("theme_primary", "#7c3aed", "appearance", "主题主色", "color", 1),
            SiteConfig.Create("theme_primary_light", "#a78bfa", "appearance", "主题浅色", "color", 2),
            SiteConfig.Create("theme_primary_dark", "#6d28d9", "appearance", "主题深色", "color", 3),
            SiteConfig.Create("theme_presets", "[{\"key\":\"purple\",\"name\":\"紫色\",\"main\":\"#7c3aed\",\"light\":\"#a78bfa\",\"dark\":\"#6d28d9\"},{\"key\":\"blue\",\"name\":\"蓝色\",\"main\":\"#3b82f6\",\"light\":\"#60a5fa\",\"dark\":\"#2563eb\"},{\"key\":\"green\",\"name\":\"绿色\",\"main\":\"#10b981\",\"light\":\"#34d399\",\"dark\":\"#059669\"},{\"key\":\"orange\",\"name\":\"橙色\",\"main\":\"#f97316\",\"light\":\"#fb923c\",\"dark\":\"#ea580c\"},{\"key\":\"pink\",\"name\":\"粉色\",\"main\":\"#ec4899\",\"light\":\"#f472b6\",\"dark\":\"#db2777\"},{\"key\":\"teal\",\"name\":\"青色\",\"main\":\"#14b8a6\",\"light\":\"#2dd4bf\",\"dark\":\"#0d9488\"}]", "appearance", "主题预设（JSON数组）", "json", 4),
            SiteConfig.Create("layout_max_width", "1200", "appearance", "页面最大宽度(px)", "number", 10),
            // 导航
            SiteConfig.Create("nav_items", "[{\"label\":\"博客\",\"path\":\"/\",\"icon\":\"icon-boke\"},{\"label\":\"归档\",\"path\":\"/archive\",\"icon\":\"icon-guidang\"},{\"label\":\"分类\",\"path\":\"/categories\",\"icon\":\"icon-folder\"},{\"label\":\"标签\",\"path\":\"/tags\",\"icon\":\"icon-biaoqian\"},{\"label\":\"友链\",\"path\":\"/links\",\"icon\":\"icon-lianjie\"},{\"label\":\"碎碎念\",\"path\":\"/message\",\"icon\":\"icon-liuyan\"},{\"label\":\"关于\",\"path\":\"/about\",\"icon\":\"icon-guanyu\"},{\"label\":\"塔罗\",\"path\":\"/tarot\",\"icon\":\"🔮\"}]", "navigation", "导航菜单项（JSON数组）", "json", 1),
            SiteConfig.Create("search_placeholder", "搜索文章...", "navigation", "搜索框提示文字", "string", 2),
            // 页脚
            SiteConfig.Create("footer_copyright", "© {year} {site_name} · 小赵同学的技术博客", "footer", "版权文本（支持{year}{site_name}占位）", "string", 1),
            SiteConfig.Create("footer_icp", "", "footer", "ICP备案号", "string", 2),
            SiteConfig.Create("footer_github", "https://github.com/lazycoat1", "footer", "页脚GitHub链接", "string", 3),
            SiteConfig.Create("about_cc_text", "本博客所有原创文章采用 CC BY-NC-SA 4.0 协议进行许可。转载请注明出处。", "footer", "版权声明", "string", 5),
        };

        await _col.InsertManyAsync(defaults);
    }
}

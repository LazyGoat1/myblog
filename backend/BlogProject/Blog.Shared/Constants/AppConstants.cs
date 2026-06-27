namespace Blog.Shared.Constants;

/// <summary>
/// 应用程序常量定义
/// 集中管理系统级别的常量值，避免硬编码分散
/// </summary>
public static class AppConstants
{
    /// <summary>公开 API 路由前缀</summary>
    public const string ApiPrefix = "api";
    /// <summary>管理后台 API 路由前缀（需要 JWT 管理员权限）</summary>
    public const string AdminPrefix = "api/admin";
    /// <summary>SignalR Hub 路由前缀</summary>
    public const string HubPrefix = "/hubs";

    /// <summary>系统角色常量</summary>
    public static class Roles
    {
        /// <summary>管理员角色</summary>
        public const string Admin = "Admin";
        /// <summary>普通用户角色</summary>
        public const string User = "User";
    }

    /// <summary>授权策略常量</summary>
    public static class Policies
    {
        /// <summary>要求管理员角色的策略名称</summary>
        public const string RequireAdmin = "RequireAdmin";
    }

    /// <summary>Redis 缓存键模板</summary>
    public static class RedisKeys
    {
        /// <summary>文章详情缓存键模板：article:{id}</summary>
        public const string ArticleCache = "article:{0}";
        /// <summary>文章列表缓存键模板</summary>
        public const string ArticleListCache = "articles:list:{0}";
        /// <summary>分类列表缓存键</summary>
        public const string CategoryCache = "categories";
        /// <summary>标签列表缓存键</summary>
        public const string TagCache = "tags";
        /// <summary>关于信息缓存键</summary>
        public const string AboutCache = "about";
        /// <summary>友链列表缓存键</summary>
        public const string LinkCache = "links";
        /// <summary>JWT 黑名单缓存键模板：token:blacklist:{token}</summary>
        public const string TokenBlacklist = "token:blacklist:{0}";
    }

    /// <summary>Minio 存储桶名称常量</summary>
    public static class MinioBuckets
    {
        /// <summary>图片存储桶</summary>
        public const string Images = "blog-images";
        /// <summary>通用文件存储桶</summary>
        public const string Files = "blog-files";
    }
}

// ============================================================
// 全局引用文件（Global Usings）
// ============================================================
// .NET 6+ 特性：在此声明的 using 会自动应用到整个项目的所有 .cs 文件
// 无需在每个 Controller 中重复添加这些 using 语句
//
//
// 当前包含：
//   Blog.Shared.DTOs      - 数据传输对象（ArticleDto, CategoryDto, TagDto...）
//   Blog.Shared.Requests   - 请求模型（LoginRequest, CreateArticleRequest...）
//   Blog.Shared.Responses  - 统一响应封装（ApiResponse<T>, PagedResult<T>）
//   Blog.Shared.Constants  - 系统常量（AppConstants: 角色/策略/Redis键等）
// ============================================================

global using Blog.Shared.DTOs;
global using Blog.Shared.Requests;
global using Blog.Shared.Responses;
global using Blog.Shared.Constants;

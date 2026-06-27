# 个人博客系统

前后端分离的现代博客系统，支持 Markdown/富文本编辑、文章回收站、数据统计、塔罗占卜等功能。

## 技术栈

| 层级 | 技术 |
|------|------|
| **后端框架** | .NET 8 Web API |
| **架构模式** | DDD（领域驱动设计）五层架构 |
| **数据存储** | MongoDB（文档）+ MySQL（关系型）|
| **缓存** | Redis |
| **对象存储** | Minio |
| **认证** | JWT 双 Token（Access + Refresh）|
| **实时通信** | SignalR |
| **限流** | AspNetCoreRateLimit |
| **日志** | NLog（控制台 + 文件 + MongoDB）|
| **映射** | AutoMapper |
| **验证** | FluentValidation |
| **ORM** | SqlSugar |
| **前端博客** | Vue 3 + Vite + NaiveUI + Markdown |
| **管理后台** | Vue 3 + Vite + Ant Design Vue + TinyMCE |

## 项目结构

```
blog/src/
├── backend/                 # 后端 .NET 8 DDD
│   └── BlogProject/
│       ├── Blog.API/         # 表现层
│       ├── Blog.Application/ # 应用层
│       ├── Blog.Domain/      # 领域层
│       ├── Blog.Infrastructure/ # 基础设施层
│       └── Blog.Shared/      # 共享层
├── front-blog/              # 前端博客（Vue 3 + Vite）
└── web-antd/                # 管理后台（Vue 3 + Vite）
```

## 功能特性

- **文章管理**：Markdown / 富文本双编辑器，分类标签，置顶精选，回收站软删除，评论系统
- **站点配置**：导航菜单、主题色、个人信息、页脚等动态字典表配置，Redis 缓存即时生效
- **数据统计**：访客量趋势、省份分布、热门文章排行，IP 地理位置自动解析
- **实时推送**：新文章/新评论 SignalR 通知，系统日志实时推送到管理端
- **文件管理**：Minio 对象存储，图片自动压缩，封面上传
- **塔罗占卜**：78 张塔罗牌，4 种牌阵，每日限抽一次
- **碎碎念**：富文本编辑，图文混排，心情标记
- **代码高亮**：highlight.js 语法着色，深浅主题适配，一键复制

## 启动

### 后端
```bash
cd backend/BlogProject
dotnet run --project Blog.API
```

### 前端博客
```bash
cd front-blog
npm install && npm run dev
```

### 管理后台
```bash
cd web-antd
npm install && npm run dev
```

## 许可证

MIT

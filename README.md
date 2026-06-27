>

# 博客系统技术文档

## 项目概述

个人博客系统，前后端分离架构。服务器 `218.244.155.112`。

## 项目结构

```
blog/src/
├── backend/               # 后端 .NET 8 DDD
│   └── BlogProject/
│       ├── Blog.API/       # 表现层
│       ├── Blog.Application/ # 应用层
│       ├── Blog.Domain/    # 领域层
│       ├── Blog.Infrastructure/ # 基础设施层
│       └── Blog.Shared/    # 共享层
├── front-blog/            # 前端博客 (Vue 3 + Vite + NaiveUI)
└── web-antd/              # 管理后台 (Vue 3 + Vite + Ant Design)
```

---

## 数据库

| 服务 | 地址 | 数据库 | 认证 |
|------|------|--------|------|
| MongoDB | 218.244.155.112:27017 | BlogDB | admin / root@LETHE |
| MySQL | 218.244.155.112:3306 | BlogDB | root / root@LETHE |
| Redis | 218.244.155.112:6379 | - | root@LETHE |
| Minio | 218.244.155.112:9000 | - | admin / admin123456 |

### MongoDB 集合

| 集合 | 说明 |
|------|------|
| articles | 文章（含 Markdown 原始内容 + HTML 渲染） |
| categories | 分类 |
| tags | 标签 |
| comments | 评论 |
| about | 关于页信息（单例） |
| friend_links | 友情链接 |
| messages | 碎碎念/说说 |
| site_configs | 站点配置字典表（Key-Value） |
| system_logs | 系统日志（前端可查看） |
| visit_logs | 访客浏览记录（含 IP 省份） |
| tarot_readings | 塔罗占卜记录 |

### MySQL 表

| 表 | 说明 |
|------|------|
| sys_user | 用户账户（SqlSugar CodeFirst） |

---

## 后端 API 端点

### 文章 (Articles)

| 方法 | 路径 | 权限 | 说明 |
|------|------|------|------|
| GET | /api/articles | 公开 | 列表（分页/分类/标签/搜索/排序） |
| GET | /api/articles/{id} | 公开 | 详情 |
| GET | /api/articles/slug/{slug} | 公开 | 按 Slug 查询 |
| GET | /api/articles/{id}/prev | 公开 | 上一篇 |
| GET | /api/articles/{id}/next | 公开 | 下一篇 |
| GET | /api/articles/{id}/related | 公开 | 相关推荐 |
| GET | /api/articles/archive | 公开 | 归档（年月分组） |
| GET | /api/articles/search | 公开 | 搜索 |
| POST | /api/articles/{id}/like | 公开 | 点赞（24h/IP限制） |

### 管理后台 (Admin) - 需 JWT + Admin 角色

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | /api/admin/articles | 创建文章 |
| PUT | /api/admin/articles/{id} | 更新文章 |
| DELETE | /api/admin/articles/{id} | 软删除（移入回收站） |
| POST | /api/admin/articles/{id}/restore | 从回收站恢复 |
| DELETE | /api/admin/articles/{id}/permanent | 永久删除 |
| GET | /api/admin/articles/trash | 回收站列表 |
| POST | /api/admin/categories | 创建分类 |
| PUT | /api/admin/categories/{id} | 更新分类 |
| DELETE | /api/admin/categories/{id} | 删除分类 |
| POST | /api/admin/tags | 创建标签 |
| PUT | /api/admin/tags/{id} | 更新标签 |
| DELETE | /api/admin/tags/{id} | 删除标签 |
| POST | /api/admin/links | 添加友链 |
| PUT | /api/admin/links/{id} | 更新友链 |
| DELETE | /api/admin/links/{id} | 删除友链 |
| POST | /api/admin/about | 保存关于信息 |
| POST | /api/admin/messages | 发布碎碎念 |
| DELETE | /api/admin/messages/{id} | 删除碎碎念 |

### 分类/标签 (Categories/Tags)

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/categories | 全部列表 |
| GET | /api/categories/{id} | 详情 |
| GET | /api/categories/{id}/count | 文章计数 |
| GET | /api/tags | 全部列表 |
| GET | /api/tags/{id} | 详情 |
| GET | /api/tags/{id}/count | 文章计数 |

### 评论 (Comments)

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/comments?articleId={id} | 文章评论列表 |
| POST | /api/comments | 发表评论（限流 10次/分） |

### 认证 (Auth)

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | /api/auth/login | 登录（返回 AccessToken + RefreshToken） |
| POST | /api/auth/register | 注册 |
| POST | /api/auth/refresh | 刷新 Token |
| GET | /api/auth/profile | 当前用户信息（需 JWT） |
| POST | /api/auth/change-password | 修改密码（需 JWT） |
| POST | /api/auth/logout | 登出（Token 入黑名单） |

### 站点配置 (SiteConfig)

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/site/config/config | 全部配置（Key-Value 字典） |
| GET | /api/site/config/admin/config/{group} | 按分组查询（需 Admin） |
| POST | /api/site/config/admin/config | 批量保存（需 Admin） |
| DELETE | /api/site/config/admin/reset | 重置默认（需 Admin） |

### 数据分析 (Analytics)

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/admin/analytics/overview | 概览（今日/总访问/文章/评论） |
| GET | /api/admin/analytics/daily-visits | 近7天每日访问 |
| GET | /api/admin/analytics/province-dist | 省份分布 Top10 |
| GET | /api/admin/analytics/hot-articles | 热门文章 Top10 |
| GET | /api/admin/analytics/recent-visits | 最近访问记录 |

### 系统 (System)

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/system/health | 健康检查 |
| GET | /api/system/logs | 系统日志（分页/筛选） |
| DELETE | /api/system/logs/clean | 清理旧日志 |

### 上传 (Upload)

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | /api/upload/image | 上传图片到 Minio（需 JWT，10MB） |
| POST | /api/upload/file | 上传文件到 Minio（需 JWT，50MB） |

### 塔罗 (Tarot)

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/tarot/status | 检查今天是否已抽 |
| POST | /api/tarot/draw | 抽牌保存（IP控制每日一次） |
| GET | /api/tarot/history | 历史记录 |
| DELETE | /api/tarot/history/{id} | 删除记录 |

---

## JWT 认证

- **AccessToken**: 有效期 1 小时，HMAC-SHA256 签名
- **RefreshToken**: 有效期 7 天
- **黑名单**: 登出后 Token 加入 Redis，有效期至原 Token 过期
- **默认管理员**: admin / admin123（MySQL sys_user 表）

---

## Redis 缓存策略

| 缓存键 | 内容 | TTL |
|------|------|-----|
| categories | 分类列表 | 1h |
| tags | 标签列表 | 1h |
| about | 关于信息 | 1h |
| links | 友链列表 | 1h |
| site_config | 站点配置 | 1h |
| token:blacklist:{token} | JWT 黑名单 | 跟随 Token 过期 |
| like:{articleId}:{ip} | 点赞限制 | 24h |

---

## SignalR 实时推送

| Hub | 路径 | 事件 | 说明 |
|------|------|------|------|
| BlogHub | /hubs/blog | NewArticle | 新文章通知 |
| BlogHub | /hubs/blog | NewComment | 新评论通知 |
| LogHub | /hubs/log | NewLog | 系统日志推送（仅 Admin） |

---

## Docker 部署

### MongoDB
```bash
docker run --name my-mongodb -d -p 27017:27017 \
  -e MONGO_INITDB_ROOT_USERNAME=admin \
  -e MONGO_INITDB_ROOT_PASSWORD=root@LETHE \
  -v /data/mongodb:/data/db mongo
```

### MySQL
```bash
docker run --name my-mysql -d -p 3306:3306 \
  -e MYSQL_ROOT_PASSWORD=root@LETHE \
  -v /data/mysql:/var/lib/mysql mysql:8
```

### Redis
```bash
docker run --name my-redis -d -p 6379:6379 \
  --requirepass root@LETHE redis
```

### Minio
```bash
docker run --name my-minio -d -p 9000:9000 -p 9001:9001 \
  -e MINIO_ROOT_USER=admin \
  -e MINIO_ROOT_PASSWORD=admin123456 \
  -v /data/minio:/data minio/minio server /data --console-address ":9001"
```

---

## 启动命令

### 后端
```bash
cd backend/BlogProject
dotnet run --project Blog.API
# 默认启动 http://localhost:5042 / https://localhost:7093
# Swagger: https://localhost:7093/swagger
```

### 前端博客
```bash
cd front-blog
npm install
npm run dev
# 默认启动 http://localhost:5173
```

### 管理后台
```bash
cd web-antd
npm install
npm run dev
# 默认启动 http://localhost:5666
```

---

## 站点配置字典表 (SiteConfig)

可通过管理后台动态修改。分组：

- **general**: site_name, site_description, site_logo, site_favicon, site_language
- **profile**: profile_name, profile_avatar, profile_title, profile_bio, profile_github, profile_email, profile_location
- **hero**: hero_title, hero_subtitle, hero_background, hero_overlay_opacity
- **appearance**: theme_primary, theme_primary_light, theme_primary_dark, theme_presets, layout_max_width, layout_sidebar_width
- **navigation**: nav_items (JSON数组), search_placeholder
- **footer**: footer_copyright, footer_icp, footer_github, footer_email, about_cc_text
- **seo**: site_keywords

---

## 塔罗功能

- 78 张牌（22 大阿尔卡纳 + 56 小阿尔卡纳）
- 4 种牌阵：单张/三张/凯尔特十字/恋情牌阵
- 每种牌阵每天可各玩一次
- 结果存储 localStorage（tarot_YYYY-MM-DD），次日自动重置
- 图鉴浏览全部卡牌正逆位含义

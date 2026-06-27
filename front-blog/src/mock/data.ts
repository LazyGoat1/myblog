import type { Article, Category, Tag, AboutInfo, Comment, FriendLink, Message } from '../types'

// ── Categories ──────────────────────────────────────────────
export const categories: Category[] = [
  { id: "1", name: '前端开发', slug: "frontend", articleCount: 0, description: 'HTML、CSS、JavaScript、Vue、React 等前端技术' },
  { id: "2", name: '后端开发', slug: "backend", articleCount: 0, description: 'Node.js、Python、Go、数据库等技术' },
  { id: "3", name: 'DevOps', slug: "devops", articleCount: 0, description: 'CI/CD、Docker、Kubernetes、云服务' },
  { id: "4", name: '人工智能', slug: "ai", articleCount: 0, description: '机器学习、深度学习、LLM、AI 工具' },
  { id: "5", name: '工具推荐', slug: "tools", articleCount: 0, description: '开发工具、效率工具、浏览器插件' },
  { id: "6", name: '随笔思考', slug: "essays", articleCount: 0, description: '技术感悟、职业发展、生活记录' },
]

// ── Tags ────────────────────────────────────────────────────
export const tags: Tag[] = [
  { id: "1", name: 'Vue', slug: "vue", articleCount: 0 },
  { id: "2", name: 'React', slug: "react", articleCount: 0 },
  { id: "3", name: 'TypeScript', slug: "typescript", articleCount: 0 },
  { id: "4", name: 'Node.js', slug: "nodejs", articleCount: 0 },
  { id: "5", name: 'CSS', slug: "css", articleCount: 0 },
  { id: "6", name: 'Docker', slug: "docker", articleCount: 0 },
  { id: "7", name: 'Git', slug: "git", articleCount: 0 },
  { id: "8", name: 'Python', slug: "python", articleCount: 0 },
  { id: "9", name: '性能优化', slug: "performance", articleCount: 0 },
  { id: "10", name: '设计模式', slug: "design-patterns", articleCount: 0 },
  { id: "11", name: '开源', slug: "open-source", articleCount: 0 },
  { id: "12", name: '教程', slug: "tutorial", articleCount: 0 },
]

// ── Helper to get tag name by id ───────────────────────────
export function getTagById(id: string): Tag | undefined {
  return tags.find(t => String(t.id) === id)
}
export function getCategoryById(id: string): Category | undefined {
  return categories.find(c => String(c.id) === id)
}

// ── Articles ────────────────────────────────────────────────
export const articles: Article[] = [
  {
    id: "1",
    title: 'Vue 3 Composition API 完全指南：从入门到精通',
    slug: 'vue3-composition-api-guide',
    excerpt: '深入理解 Vue 3 Composition API 的核心概念，包括 ref、reactive、computed、watch 以及生命周期钩子的使用技巧。',
    content: `# Vue 3 Composition API 完全指南

## 前言

Vue 3 引入的 Composition API 是 Vue 生态系统中最重要的变革之一。它不仅提供了更好的逻辑复用能力，还带来了更清晰的代码组织方式。

## 为什么需要 Composition API？

在 Vue 2 中，我们使用 Options API 来组织组件逻辑。但随着组件变得复杂，Options API 的局限性逐渐显现：

- **逻辑分散**：同一个功能的代码被拆分到 data、methods、computed 等不同选项中
- **难以复用**：mixins 存在命名冲突、来源不清晰等问题
- **类型推导困难**：TypeScript 支持不够友好

## ref 与 reactive

\`\`\`typescript
import { ref, reactive } from 'vue'

// ref 适用于基本类型
const count = ref(0)
const message = ref('Hello Vue 3')

// reactive 适用于对象
const state = reactive({
  user: { name: 'Alice', age: 25 },
  items: ['apple', 'banana']
})
\`\`\`

## computed 计算属性

\`\`\`typescript
import { computed, ref } from 'vue'

const firstName = ref('John')
const lastName = ref('Doe')

const fullName = computed(() => \`\${firstName.value} \${lastName.value}\`)
\`\`\`

## watch 与 watchEffect

\`\`\`typescript
import { watch, watchEffect, ref } from 'vue'

const searchQuery = ref('')

// watch：明确指定监听源
watch(searchQuery, (newVal, oldVal) => {
  console.log(\`搜索词从 "\${oldVal}" 变为 "\${newVal}"\`)
})

// watchEffect：自动追踪依赖
watchEffect(() => {
  console.log(\`当前搜索: \${searchQuery.value}\`)
})
\`\`\`

## 总结

Composition API 让 Vue 应用的代码组织更加灵活，特别适合构建大型复杂应用。掌握它是现代 Vue 开发者的必备技能。`,
    categoryId: "1",
    tagIds: ["", "", ""],
    createdAt: '2026-06-15',
    updatedAt: '2026-06-20',
    views: 3420,
    likes: 256,
    commentsCount: 0,
    isPinned: true,
    isFeatured: true,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: true,
  },
  {
    id: "2",
    title: 'TypeScript 5.x 新特性实战：装饰器、const 类型参数与更多',
    slug: 'typescript-5-new-features',
    excerpt: 'TypeScript 5.x 带来了许多激动人心的新特性，本文将通过实际案例带你了解装饰器、const 类型参数等核心更新。',
    content: `# TypeScript 5.x 新特性实战

## 装饰器（Decorators）

TypeScript 5.0 引入了全新的装饰器标准，与 ECMAScript 提案保持一致：

\`\`\`typescript
function logged(target: any, context: ClassMethodDecoratorContext) {
  const methodName = String(context.name)
  function replacementMethod(this: any, ...args: any[]) {
    console.log(\`调用 \${methodName}(\`, ...args, \`)\`)
    const result = target.call(this, ...args)
    console.log(\`返回: \`, result)
    return result
  }
  return replacementMethod
}

class Calculator {
  @logged
  add(a: number, b: number): number {
    return a + b
  }
}
\`\`\`

## const 类型参数

\`\`\`typescript
// 之前需要 as const
const colors = ['red', 'green', 'blue'] as const

// TypeScript 5.0 可以使用 const 类型参数
function getColors<const T extends readonly string[]>(colors: T): T {
  return colors
}
const result = getColors(['red', 'green', 'blue'])
// result 的类型是 readonly ["red", "green", "blue"]
\`\`\`

## 总结

TypeScript 5.x 的更新让类型系统更加强大和易用，值得尽快升级体验。`,
    categoryId: "1",
    tagIds: ["", ""],
    createdAt: '2026-06-10',
    updatedAt: '2026-06-10',
    views: 2890,
    likes: 198,
    commentsCount: 0,
    isPinned: false,
    isFeatured: true,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: true,
  },
  {
    id: "3",
    title: '从零搭建 CI/CD 流水线：GitHub Actions 实战',
    slug: 'github-actions-cicd-guide',
    excerpt: '手把手教你使用 GitHub Actions 搭建自动化构建、测试、部署流水线，实现真正的持续集成与持续交付。',
    content: `# 从零搭建 CI/CD 流水线

## 什么是 CI/CD？

持续集成（CI）和持续交付（CD）是现代软件开发的核心实践。GitHub Actions 为我们提供了强大且免费的 CI/CD 能力。

## 基础配置

\`\`\`yaml
name: CI/CD Pipeline

on:
  push:
    branches: [main]
  pull_request:
    branches: [main]

jobs:
  build-and-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-node@v4
        with:
          node-version: '20'
      - run: npm ci
      - run: npm run build
      - run: npm test
\`\`\`

## 多环境部署

可以将构建产物部署到不同的环境：

\`\`\`yaml
  deploy-staging:
    needs: build-and-test
    runs-on: ubuntu-latest
    environment: staging
    steps:
      - run: echo "Deploying to staging..."

  deploy-production:
    needs: deploy-staging
    runs-on: ubuntu-latest
    environment: production
    steps:
      - run: echo "Deploying to production..."
\`\`\`

## 总结

GitHub Actions 让 CI/CD 变得简单而强大，是每个开发者都应该掌握的技能。`,
    categoryId: "3",
    tagIds: ["", ""],
    createdAt: '2026-06-08',
    updatedAt: '2026-06-09',
    views: 1560,
    likes: 134,
    commentsCount: 0,
    isPinned: false,
    isFeatured: false,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: true,
  },
  {
    id: "4",
    title: 'CSS Container Queries 实战：真正的响应式组件',
    slug: 'css-container-queries',
    excerpt: 'Container Queries 让我们可以根据容器尺寸而非视口尺寸来调整样式，本文带你全面掌握这一革命性特性。',
    content: `# CSS Container Queries 实战

## 为什么需要 Container Queries？

传统 Media Queries 只能根据视口大小调整样式。但在组件化开发中，同一个组件可能被放在不同宽度的容器中——Container Queries 解决了这个痛点。

## 基础用法

\`\`\`css
/* 定义容器 */
.card-container {
  container-type: inline-size;
  container-name: card;
}

/* 根据容器尺寸调整样式 */
@container card (min-width: 400px) {
  .card {
    display: grid;
    grid-template-columns: 200px 1fr;
  }
}

@container card (max-width: 399px) {
  .card {
    display: flex;
    flex-direction: column;
  }
}
\`\`\`

## 总结

Container Queries 正在改变我们构建响应式界面的方式，浏览器支持已经相当完善，是时候在生产环境中使用了。`,
    categoryId: "1",
    tagIds: ["", ""],
    createdAt: '2026-06-01',
    updatedAt: '2026-06-01',
    views: 2100,
    likes: 176,
    commentsCount: 0,
    isPinned: false,
    isFeatured: false,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: true,
  },
  {
    id: "5",
    title: 'Node.js 流（Stream）处理大文件的最佳实践',
    slug: 'nodejs-stream-best-practices',
    excerpt: '了解 Node.js Stream 的四种类型，以及如何使用流高效处理 GB 级别的大文件而不耗尽内存。',
    content: `# Node.js 流处理大文件的最佳实践

## 为什么使用 Stream？

当你需要处理大文件时，一次性将整个文件读入内存是行不通的。Node.js 的 Stream API 允许你逐块处理数据。

## 四种 Stream 类型

- **Readable**：可读流，如 \`fs.createReadStream()\`
- **Writable**：可写流，如 \`fs.createWriteStream()\`
- **Duplex**：双工流，同时可读可写
- **Transform**：转换流，在读写之间转换数据

## 实战示例

\`\`\`javascript
const { createReadStream, createWriteStream } = require('fs')
const { Transform } = require('stream')
const { pipeline } = require('stream/promises')

// 创建一个转换流：将 CSV 转为 JSON
const csvToJson = new Transform({
  readableObjectMode: true,
  transform(chunk, encoding, callback) {
    const lines = chunk.toString().split('\\n')
    for (const line of lines) {
      if (line.trim()) {
        this.push(JSON.stringify(line.split(',')) + '\\n')
      }
    }
    callback()
  }
})

await pipeline(
  createReadStream('input.csv'),
  csvToJson,
  createWriteStream('output.json')
)
\`\`\`

## 背压处理

Stream 内置了背压（backpressure）机制。当写入端来不及处理时，读取端会自动暂停，防止内存溢出。

## 总结

Stream 是 Node.js 中最强大但也最容易被忽视的特性之一。掌握它能让你的应用处理能力提升一个量级。`,
    categoryId: "2",
    tagIds: ["", "", ""],
    createdAt: '2026-05-28',
    updatedAt: '2026-05-30',
    views: 980,
    likes: 87,
    commentsCount: 0,
    isPinned: false,
    isFeatured: false,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: false,
  },
  {
    id: "6",
    title: 'Docker 多阶段构建：将镜像体积缩小 90%',
    slug: 'docker-multi-stage-builds',
    excerpt: '通过 Docker 多阶段构建技术，将 Node.js 应用镜像从 900MB 压缩到 90MB，大幅提升部署速度。',
    content: `# Docker 多阶段构建：将镜像体积缩小 90%

## 问题

一个典型的 Node.js 应用 Docker 镜像可能高达 900MB。这不仅浪费存储空间，还拖慢了 CI/CD 流水线。

## 多阶段构建

\`\`\`dockerfile
# 第一阶段：构建
FROM node:20-alpine AS builder
WORKDIR /app
COPY package*.json ./
RUN npm ci
COPY . .
RUN npm run build

# 第二阶段：运行
FROM node:20-alpine
WORKDIR /app
COPY --from=builder /app/dist ./dist
COPY --from=builder /app/node_modules ./node_modules
EXPOSE 3000
CMD ["node", "dist/index.js"]
\`\`\`

## 进阶优化

使用 \`distroless\` 或 \`alpine\` 基础镜像，并只复制运行时必需的依赖：

\`\`\`dockerfile
FROM node:20-alpine AS builder
WORKDIR /app
COPY package*.json ./
RUN npm ci --production && npm cache clean --force
COPY . .
RUN npm run build

FROM gcr.io/distroless/nodejs20-debian12
WORKDIR /app
COPY --from=builder /app/dist ./dist
COPY --from=builder /app/node_modules ./node_modules
EXPOSE 3000
CMD ["dist/index.js"]
\`\`\`

## 总结

多阶段构建是 Docker 最佳实践中的必备技能，能让你的镜像又快又小。`,
    categoryId: "3",
    tagIds: ["", "", ""],
    createdAt: '2026-05-20',
    updatedAt: '2026-05-22',
    views: 3200,
    likes: 289,
    commentsCount: 0,
    isPinned: true,
    isFeatured: true,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: true,
  },
  {
    id: "7",
    title: 'Python 异步编程：asyncio 深入浅出',
    slug: 'python-asyncio-guide',
    excerpt: '从协程基础到高级用法，全面掌握 Python asyncio，让你的异步代码写得像同步代码一样优雅。',
    content: `# Python 异步编程：asyncio 深入浅出

## 同步 vs 异步

\`\`\`python
import asyncio

# 同步版本
def fetch_data_sync():
    import time
    time.sleep(1)
    return "data"

# 异步版本
async def fetch_data_async():
    await asyncio.sleep(1)
    return "data"
\`\`\`

## 并发执行

\`\`\`python
async def main():
    # 并发执行多个任务
    tasks = [fetch_data_async() for _ in range(10)]
    results = await asyncio.gather(*tasks)
    return results

asyncio.run(main())
\`\`\`

## 总结

asyncio 是 Python 异步编程的核心，掌握它对于构建高性能 Python 应用至关重要。`,
    categoryId: "2",
    tagIds: ["", ""],
    createdAt: '2026-05-15',
    updatedAt: '2026-05-15',
    views: 1890,
    likes: 145,
    commentsCount: 0,
    isPinned: false,
    isFeatured: false,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: false,
  },
  {
    id: "8",
    title: 'React 18 服务端组件（RSC）深度解析',
    slug: 'react-server-components-deep-dive',
    excerpt: 'React Server Components 正在改变前端架构。本文深入分析 RSC 的工作原理、优势以及与传统 SSR 的区别。',
    content: `# React 18 服务端组件深度解析

## 什么是 RSC？

React Server Components 允许组件在服务端渲染，并且不会被发送到客户端 JavaScript bundle 中。

## RSC vs SSR

- **SSR**：在服务端将组件渲染为 HTML，但客户端仍需下载完整的 JS bundle 来 hydrate
- **RSC**：组件在服务端执行，客户端只接收渲染结果，不需要对应的 JS 代码

## 客户端组件 vs 服务端组件

\`\`\`tsx
// 服务端组件（默认）
async function ArticleList() {
  const articles = await db.articles.findMany()
  return (
    <ul>
      {articles.map(a => <li key={a.id}>{a.title}</li>)}
    </ul>
  )
}

// 客户端组件
'use client'
function LikeButton() {
  const [liked, setLiked] = useState(false)
  return <button onClick={() => setLiked(!liked)}>♥ {liked ? '已赞' : '点赞'}</button>
}
\`\`\`

## 总结

RSC 是 React 未来的重要方向，理解和掌握它对于前端开发者来说越来越重要。`,
    categoryId: "1",
    tagIds: ["", "", ""],
    createdAt: '2026-05-10',
    updatedAt: '2026-05-12',
    views: 4200,
    likes: 356,
    commentsCount: 0,
    isPinned: false,
    isFeatured: true,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: true,
  },
  {
    id: "9",
    title: 'Git 高级技巧：交互式 Rebase 与 Bisect 调试',
    slug: 'git-advanced-techniques',
    excerpt: '掌握 git rebase -i 和 git bisect 这两个高级命令，让你的 Git 工作流更加高效和专业。',
    content: `# Git 高级技巧

## 交互式 Rebase

\`\`\`bash
# 合并最近 3 个提交
git rebase -i HEAD~3
\`\`\`

在编辑器中你会看到：

\`\`\`
pick abc1234 添加功能A
pick def5678 修复功能A的bug
pick ghi9012 再次修复

# 可以修改为：
pick abc1234 添加功能A
squash def5678 修复功能A的bug
squash ghi9012 再次修复
\`\`\`

## Git Bisect 二分查找 Bug

\`\`\`bash
# 开始 bisect
git bisect start
git bisect bad HEAD
git bisect good v1.0.0

# Git 会自动检出中间提交，测试后标记
git bisect good  # 或 git bisect bad

# 重复直到找到引入 bug 的提交
git bisect reset
\`\`\`

## 总结

这些高级 Git 技巧能让你在团队协作中更加游刃有余。`,
    categoryId: "5",
    tagIds: ["", ""],
    createdAt: '2026-05-05',
    updatedAt: '2026-05-05',
    views: 1350,
    likes: 112,
    commentsCount: 0,
    isPinned: false,
    isFeatured: false,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: false,
  },
  {
    id: "10",
    title: '设计模式在前端开发中的实际应用',
    slug: 'design-patterns-in-frontend',
    excerpt: '策略模式、观察者模式、装饰器模式... 这些经典设计模式在前端开发中随处可见，让我们一起来发现它们。',
    content: `# 设计模式在前端开发中的实际应用

## 观察者模式

Vue 的响应式系统本质上就是观察者模式的实现：

\`\`\`typescript
class Subject {
  private observers: Observer[] = []

  subscribe(observer: Observer) {
    this.observers.push(observer)
  }

  notify(data: any) {
    this.observers.forEach(o => o.update(data))
  }
}
\`\`\`

## 策略模式

表单验证是策略模式的经典场景：

\`\`\`typescript
const validators = {
  required: (value: string) => value.trim() ? '' : '此字段必填',
  email: (value: string) => /^\\S+@\\S+\\.\\S+$/.test(value) ? '' : '邮箱格式不正确',
  minLength: (min: number) => (value: string) =>
    value.length >= min ? '' : \`最少\${min}个字符\`,
}
\`\`\`

## 总结

设计模式不是银弹，但理解它们能帮助我们写出更清晰、可维护的代码。`,
    categoryId: "1",
    tagIds: ["", "", ""],
    createdAt: '2026-04-28',
    updatedAt: '2026-04-30',
    views: 2780,
    likes: 234,
    commentsCount: 0,
    isPinned: false,
    isFeatured: false,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: true,
  },
  {
    id: "11",
    title: '使用 Vite 构建组件库的完整指南',
    slug: 'build-component-library-with-vite',
    excerpt: '从项目配置到发布 npm，完整记录使用 Vite + TypeScript 构建一个现代化前端组件库的全过程。',
    content: `# 使用 Vite 构建组件库

## 项目初始化

\`\`\`bash
npm create vite@latest my-ui-lib -- --template vue-ts
cd my-ui-lib
npm install
\`\`\`

## Vite 库模式配置

\`\`\`typescript
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import { resolve } from 'path'

export default defineConfig({
  plugins: [vue()],
  build: {
    lib: {
      entry: resolve(__dirname, 'src/index.ts'),
      name: 'MyUILib',
      fileName: 'my-ui-lib',
    },
    rollupOptions: {
      external: ['vue'],
      output: {
        globals: { vue: 'Vue' }
      }
    }
  }
})
\`\`\`

## 发布到 npm

\`\`\`json
{
  "name": "@my-scope/my-ui-lib",
  "version": "1.0.0",
  "main": "./dist/my-ui-lib.umd.js",
  "module": "./dist/my-ui-lib.mjs",
  "types": "./dist/index.d.ts",
  "files": ["dist"]
}
\`\`\`

## 总结

Vite 的库模式让组件库的开发和构建变得异常简单，是当前构建工具的首选。`,
    categoryId: "5",
    tagIds: ["", "", "", ""],
    createdAt: '2026-04-20',
    updatedAt: '2026-04-22',
    views: 5100,
    likes: 432,
    commentsCount: 0,
    isPinned: true,
    isFeatured: true,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: true,
  },
  {
    id: "12",
    title: 'Web 性能优化实战：从 LCP 到 INP',
    slug: 'web-performance-optimization',
    excerpt: '深入理解 Core Web Vitals 指标，通过实际案例学习如何优化 LCP、FID/INP 和 CLS，提升用户体验。',
    content: `# Web 性能优化实战

## Core Web Vitals

Google 定义的三个核心指标：

- **LCP**（Largest Contentful Paint）：最大内容绘制，应 < 2.5s
- **INP**（Interaction to Next Paint）：交互到下次绘制，应 < 200ms
- **CLS**（Cumulative Layout Shift）：累计布局偏移，应 < 0.1

## 优化 LCP

\`\`\`html
<!-- 预加载关键资源 -->
<link rel="preload" href="/fonts/main.woff2" as="font" crossorigin>
<link rel="preload" href="/hero.webp" as="image">

<!-- 内联关键 CSS -->
<style>
  .hero { background: #1a1a2e; min-height: 100vh; }
</style>
\`\`\`

## 图片优化

\`\`\`html
<picture>
  <source srcset="/hero.avif" type="image/avif">
  <source srcset="/hero.webp" type="image/webp">
  <img src="/hero.jpg" alt="Hero" loading="lazy" width="1200" height="600">
</picture>
\`\`\`

## 总结

性能优化是持续的过程，需要测量、优化、再测量的循环。但每一点改进都对用户体验有实质性的提升。`,
    categoryId: "1",
    tagIds: ["", "", "", ""],
    createdAt: '2026-04-15',
    updatedAt: '2026-04-18',
    views: 3600,
    likes: 298,
    commentsCount: 0,
    isPinned: false,
    isFeatured: true,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: true,
  },
  {
    id: "13",
    title: 'AI 辅助编程：如何高效使用 GitHub Copilot',
    slug: 'ai-assisted-programming-copilot',
    excerpt: '分享使用 GitHub Copilot 一年的经验，包括最佳实践、常见陷阱以及如何最大化 AI 编程助手的价值。',
    content: `# AI 辅助编程：如何高效使用 GitHub Copilot

## 写好注释

Copilot 通过上下文理解你的意图。清晰的注释能让它更准确地生成代码：

\`\`\`typescript
// 从用户列表中过滤出年龄大于18且已验证邮箱的用户，按注册日期降序排列
const activeUsers = users
  .filter(u => u.age > 18 && u.emailVerified)
  .sort((a, b) => b.registeredAt - a.registeredAt)
\`\`\`

## 分步引导

对于复杂任务，分步骤让 AI 帮你：

1. 先写函数签名和文档注释
2. 让 Copilot 生成实现
3. Review 并修改
4. 让 Copilot 生成测试用例

## 总结

AI 是强大的辅助工具，但代码审查和架构决策仍然需要开发者的专业判断。`,
    categoryId: "4",
    tagIds: [""],
    createdAt: '2026-04-10',
    updatedAt: '2026-04-10',
    views: 4500,
    likes: 389,
    commentsCount: 0,
    isPinned: false,
    isFeatured: false,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: true,
  },
  {
    id: "14",
    title: '我的 2026 年技术栈选择与思考',
    slug: 'my-2026-tech-stack',
    excerpt: '分享我在 2026 年选择技术栈的思考过程，以及为什么在某些场景下选择了"非主流"方案。',
    content: `# 我的 2026 年技术栈选择与思考

## 前端

- **框架**：Vue 3 + Nuxt 3（SSR 项目），React + Next.js（复杂交互）
- **样式**：UnoCSS + Naive UI
- **状态管理**：Pinia
- **构建工具**：Vite

## 后端

- **主语言**：TypeScript（Node.js）
- **框架**：Hono（轻量 API），NestJS（大型项目）
- **数据库**：PostgreSQL + Prisma ORM
- **缓存**：Redis

## DevOps

- **CI/CD**：GitHub Actions
- **部署**：Docker + Kubernetes
- **监控**：Grafana + Prometheus

## 关键原则

1. **简单优先**：能用简单方案就不用复杂方案
2. **类型安全**：全栈 TypeScript
3. **DX 优先**：好的开发体验带来好的产品

## 总结

技术栈没有银弹，关键是选择适合团队和项目需求的工具。`,
    categoryId: "6",
    tagIds: ["", "", "", ""],
    createdAt: '2026-04-01',
    updatedAt: '2026-04-05',
    views: 6700,
    likes: 512,
    commentsCount: 0,
    isPinned: false,
    isFeatured: true,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: true,
  },
  {
    id: "15",
    title: '给技术博主的 10 条写作建议',
    slug: 'writing-tips-for-tech-bloggers',
    excerpt: '总结了多年技术写作的经验，从选题、结构、排版到推广，让你的技术文章更有影响力。',
    content: `# 给技术博主的 10 条写作建议

## 1. 解决一个具体问题

最好的技术文章解决了一个真实存在的问题。避免"XX 入门教程"这样泛泛的标题，改成"如何用 XX 解决 YY 问题"。

## 2. 先写大纲

在动笔前先列出文章结构，确保逻辑清晰。

## 3. 代码要能跑

每个代码示例都应该是可以复制粘贴直接运行的。

## 4. 用图表辅助说明

一张好的架构图胜过千言万语。

## 5. 定期更新

技术文章是有保质期的。定期检查和更新你的旧文章。

## 总结

坚持写作是技术成长的最佳途径之一。开始写，持续写，你会看到不一样的自己。`,
    categoryId: "6",
    tagIds: ["", ""],
    createdAt: '2026-03-25',
    updatedAt: '2026-03-25',
    views: 2300,
    likes: 187,
    commentsCount: 0,
    isPinned: false,
    isFeatured: false,
    contentHtml: "", categoryName: "", tagNames: [], isPopular: false,
  },
]

// ── Comments (sample for article 1) ──────────────────────────
export const comments: Comment[] = [
  { id: "1", articleId: "1", author: '读者A', avatar: '', content: '写得非常好，Composition API 确实比 Options API 灵活很多！', createdAt: '2026-06-16', likes: 12 },
  { id: "2", articleId: "1", author: '读者B', avatar: '', content: 'watchEffect 那部分讲得很清楚，之前一直搞不懂和 watch 的区别。', createdAt: '2026-06-17', likes: 5 },
  { id: "3", articleId: "1", author: '张三', avatar: '', content: '谢谢支持！有问题欢迎交流。', createdAt: '2026-06-17', likes: 3 },
]

// ── About Info ───────────────────────────────────────────────
export const aboutInfo: AboutInfo = {
  name: '张三',
  avatar: '',
  title: '全栈开发者 / 技术博主',
  bio: '热爱开源，专注于前端开发和云原生技术。相信技术可以改变世界，坚持写作分享知识。工作之余喜欢跑步、摄影和探索新的咖啡店。',
  techStack: ['Vue.js', 'React', 'TypeScript', 'Node.js', 'Python', 'Docker', 'Kubernetes', 'PostgreSQL'],
  github: 'https://github.com/zhangsan',
  email: 'zhangsan@example.com',
  website: 'https://zhangsan.dev',
  location: '北京 · 中国',
  skills: [
    { name: 'Vue.js', level: 95, category: '前端' },
    { name: 'React', level: 85, category: '前端' },
    { name: 'TypeScript', level: 90, category: '语言' },
    { name: 'Node.js', level: 88, category: '后端' },
    { name: 'Python', level: 75, category: '后端' },
    { name: 'Docker', level: 82, category: 'DevOps' },
    { name: 'Kubernetes', level: 70, category: 'DevOps' },
    { name: 'PostgreSQL', level: 80, category: '数据库' },
  ],
  timeline: [
    { year: '2026', title: '成为自由开发者', description: '开始独立接项目，同时维护技术博客' },
    { year: '2024', title: '加入某科技公司', description: '担任高级前端工程师，负责核心产品的前端架构' },
    { year: '2022', title: '开始技术博客', description: '在 GitHub Pages 上搭建了第一个博客，开始技术写作' },
    { year: '2020', title: '本科毕业', description: '计算机科学与技术专业，校招进入互联网行业' },
  ],
}

// ── Helper Functions ─────────────────────────────────────────
export function getPinnedArticles(): Article[] {
  return articles.filter(a => a.isPinned).sort((a, b) => b.createdAt.localeCompare(a.createdAt))
}

export function getFeaturedArticles(): Article[] {
  return articles.filter(a => a.isFeatured).sort((a, b) => b.createdAt.localeCompare(a.createdAt))
}

export function getPopularArticles(): Article[] {
  return [...articles].sort((a, b) => b.views - a.views)
}

export function getArticlesByCategory(categoryId: string): Article[] {
  return articles.filter(a => String(a.categoryId) === categoryId).sort((a, b) => b.createdAt.localeCompare(a.createdAt))
}

export function getArticlesByTag(tagId: string): Article[] {
  return articles.filter(a => a.tagIds.includes(tagId)).sort((a, b) => b.createdAt.localeCompare(a.createdAt))
}

export function getRelatedArticles(article: Article, limit = 4): Article[] {
  return articles
    .filter(a => a.id !== article.id && (a.categoryId === article.categoryId || a.tagIds.some(t => article.tagIds.includes(t))))
    .sort((a, b) => b.views - a.views)
    .slice(0, limit)
}

export function getPrevArticle(article: Article): Article | null {
  const sorted = [...articles].sort((a, b) => b.createdAt.localeCompare(a.createdAt))
  const idx = sorted.findIndex(a => a.id === article.id)
  return idx > 0 ? sorted[idx - 1] : null
}

export function getNextArticle(article: Article): Article | null {
  const sorted = [...articles].sort((a, b) => b.createdAt.localeCompare(a.createdAt))
  const idx = sorted.findIndex(a => a.id === article.id)
  return idx < sorted.length - 1 ? sorted[idx + 1] : null
}

export function searchArticles(query: string): Article[] {
  const q = query.toLowerCase()
  return articles.filter(a =>
    a.title.toLowerCase().includes(q) ||
    a.excerpt.toLowerCase().includes(q) ||
    a.content.toLowerCase().includes(q)
  ).sort((a, b) => b.createdAt.localeCompare(a.createdAt))
}

export function getArchiveGroups(): { year: number; months: { month: number; articles: Article[] }[] }[] {
  const map = new Map<number, Map<number, Article[]>>()
  articles.forEach(a => {
    const d = new Date(a.createdAt)
    const y = d.getFullYear()
    const m = d.getMonth() + 1
    if (!map.has(y)) map.set(y, new Map())
    const yearMap = map.get(y)!
    if (!yearMap.has(m)) yearMap.set(m, [])
    yearMap.get(m)!.push(a)
  })
  const result: { year: number; months: { month: number; articles: Article[] }[] }[] = []
  const sortedYears = [...map.keys()].sort((a, b) => b - a)
  for (const year of sortedYears) {
    const months = [...map.get(year)!.entries()]
      .sort((a, b) => b[0] - a[0])
      .map(([month, arts]) => ({ month, articles: arts }))
    result.push({ year, months })
  }
  return result
}

export function getCommentsByArticleId(articleId: string): Comment[] {
  return comments.filter(c => String(c.articleId) === articleId)
}

export function getCategoryArticleCount(categoryId: string): number {
  return articles.filter(a => String(a.categoryId) === categoryId).length
}

export function getTagArticleCount(tagId: string): number {
  return articles.filter(a => a.tagIds.includes(tagId)).length
}
// ── Friend Links ──────────────────────────────────────────
export const friendLinks: FriendLink[] = [
  { id: "1", name: '阮一峰的网络日志', url: 'https://www.ruanyifeng.com/blog/', avatar: '', description: '科技爱好者周刊，记录每周值得分享的科技内容' },
  { id: "2", name: '张鑫旭的博客', url: 'https://www.zhangxinxu.com/', avatar: '', description: '鑫空间-鑫生活，专注前端技术分享' },
  { id: "3", name: '酷壳 CoolShell', url: 'https://coolshell.cn/', avatar: '', description: '享受编程和技术所带来的快乐' },
  { id: "4", name: '美团技术团队', url: 'https://tech.meituan.com/', avatar: '', description: '美团技术团队博客，分享一线技术实践' },
  { id: "5", name: '计算机科学入门', url: 'https://cs101.cn/', avatar: '', description: '面向初学者的计算机科学学习指南' },
  { id: "6", name: '前端之巅', url: 'https://frontendmastery.com/', avatar: '', description: '关注前端技术发展，深度解读前端生态' },
]

// ── Messages (碎碎念) ─────────────────────────────────────
export const messages: Message[] = [
  { id: "1", content: '今天终于把博客的主题搞好了，黑白简约风，干净利落。写代码和写文章一样，少即是多。', createdAt: '2026-06-21', mood: '😌' },
  { id: "2", content: '研究了 Vue 3 的 Composition API，越用越香。逻辑复用真的比 mixin 清晰太多了。', createdAt: '2026-06-18', mood: '🤔' },
  { id: "3", content: '发现一个好用的工具：UnoCSS，比 Tailwind 快一个数量级，Vite 集成也丝滑。', createdAt: '2026-06-15', mood: '🔥' },
  { id: "4", content: '周末把博客从 Hexo 迁移到了自己写的项目上，自由度大太多了。虽然折腾但也学到了很多。', createdAt: '2026-06-10', mood: '💪' },
  { id: "5", content: '最近在看 TypeScript 5.x 的装饰器提案，感觉 JS 越来越像 Java 了…但确实好用。', createdAt: '2026-06-05', mood: '😅' },
  { id: "6", content: '买了一本《代码整洁之道》，读了一半觉得之前的代码都是什么鬼。强烈推荐每个程序员都看看。', createdAt: '2026-05-28', mood: '📖' },
  { id: "7", content: '昨天写了一个 Docker 多阶段构建的教程，镜像从 900MB 瘦到 90MB，爽！', createdAt: '2026-05-22', mood: '🎉' },
  { id: "8", content: '前端卷归卷，但每学到一个新东西还是有满满的成就感。保持热爱，保持好奇。', createdAt: '2026-05-15', mood: '✨' },
]

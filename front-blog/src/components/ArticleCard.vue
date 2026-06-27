<script setup lang="ts">
import { fmtDateTime } from "../utils/format";

import type { Article } from '../types'
import { getCategoryById } from '../mock/data'

const props = defineProps<{ article: Article }>()

const category = getCategoryById(props.article.categoryId)

const gradients = [
  'linear-gradient(135deg, #667eea 0%, #764ba2 100%)',
  'linear-gradient(135deg, #f093fb 0%, #f5576c 100%)',
  'linear-gradient(135deg, #4facfe 0%, #00f2fe 100%)',
  'linear-gradient(135deg, #43e97b 0%, #38f9d7 100%)',
  'linear-gradient(135deg, #fa709a 0%, #fee140 100%)',
  'linear-gradient(135deg, #a18cd1 0%, #fbc2eb 100%)',
]
const coverIdx = typeof props.article.id === 'number' ? props.article.id : [...props.article.id].reduce((a, c) => a + c.charCodeAt(0), 0)
const coverBg = gradients[coverIdx % gradients.length]


</script>

<template>
  <router-link :to="{ name: 'ArticleDetail', params: { id: article.id } }" class="article-card">
    <div class="card-cover" :style="article.cover ? { backgroundImage: `url(${article.cover})`, backgroundSize: 'cover', backgroundPosition: 'center' } : { background: coverBg }">
      <div class="cover-inner">
        <span v-if="article.isPinned" class="cover-pin">置顶</span>
      </div>
    </div>
    <div class="card-body">
      <div class="card-top">
        <span v-if="category" class="card-category"><i class="iconfont icon-folder" /> {{ category.name }}</span>
        <span class="card-date"><i class="iconfont icon-time" /> {{ fmtDateTime(article.createdAt) }}</span>
      </div>
      <h3 class="card-title">{{ article.title }}</h3>
      <p class="card-summary">{{ article.excerpt }}</p>
      <div class="card-meta">
        <span><i class="iconfont icon-eye" /> {{ article.views }}</span>
        <span><i class="iconfont icon-dianzan" /> {{ article.likes }}</span>
        <span>{{ ((article.excerpt || '') + article.content || '').replace(/[#*`>\-\[\]!()~\s\n\r]/g, '').length }} 字</span>
        <span><i class="iconfont icon-pinglun" /> {{ article.commentsCount }}</span>
      </div>
    </div>
  </router-link>
</template>

<style scoped>
.article-card { transition: border-color .2s, box-shadow .2s; 
  display: flex; gap: 0; background: #fff; border-radius: 8px; overflow: hidden;
  border: 1px solid #ebeef5; text-decoration: none; color: inherit;
  transition: box-shadow .2s, transform .2s; margin-bottom: 16px;
}
.article-card:hover { box-shadow: 0 4px 20px rgba(0,0,0,0.06); transform: translateY(-2px); }

.card-cover {
  flex-shrink: 0; width: 200px; min-height: 150px; position: relative;
  display: flex; align-items: flex-end;
}
.cover-inner { padding: 12px; }
.cover-pin {
  background: rgba(255,255,255,0.25); backdrop-filter: blur(6px);
  color: #fff; font-size: 11px; font-weight: 600; padding: 2px 10px; border-radius: 4px;
}

.card-body {
  flex: 1; min-width: 0; padding: 16px 20px;
  display: flex; flex-direction: column; justify-content: center;
}
.card-top { display: flex; align-items: center; gap: 12px; margin-bottom: 6px; font-size: 12px; color: #909399; }
.card-top .iconfont { font-size: 12px; margin-right: 2px; }
.card-category { color: #606266; font-weight: 500; }
.card-title {
  font-family: var(--blog-serif); font-size: 17px; font-weight: 700; margin: 0 0 6px;
  line-height: 1.4; color: #303133;
  display: -webkit-box; -webkit-line-clamp: 2; -webkit-box-orient: vertical; overflow: hidden;
}
.card-summary {
  font-size: 13.5px; color: #606266; margin: 0 0 8px; line-height: 1.65;
  display: -webkit-box; -webkit-line-clamp: 2; -webkit-box-orient: vertical; overflow: hidden;
}
.card-meta {
  display: flex; gap: 14px; font-size: 12px; color: #909399; margin-top: auto;
}
.card-meta .iconfont { font-size: 12px; margin-right: 2px; }

@media (max-width: 600px) {
  .article-card { flex-direction: column; }
  .card-cover { width: 100%; min-height: 160px; }
}

.article-card:hover { border-color: var(--accent); box-shadow: 0 4px 12px rgba(0,0,0,0.08); }

.article-card:hover .card-title { color: var(--accent); }
</style>
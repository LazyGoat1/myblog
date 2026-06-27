<script setup lang="ts">
import { fmtDateTime } from "../utils/format";
import { computed, ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import type { Article, Tag } from '../types'
import * as api from '../api'
import { getPopularArticles as mockPopular, tags as mockTags } from '../mock/data'

const router = useRouter()
const hotPosts = ref<Article[]>([])
const tags = ref<Tag[]>([])
const sidebarLoading = ref(true)
// 个人信息（从站点配置获取，失败用默认值）
const profile = ref({ name: '小赵同学', avatar: '', title: '', github: '', email: '' })
const stats = ref({ articles: 0, categories: 0, tags: 0 })

onMounted(async () => {
  // 🔥 全部并行请求，不串行等待
  const [hotRes, tagRes, catRes, artRes, aboutRes] = await Promise.allSettled([
    api.getPopularArticles().catch(() => mockPopular()),
    api.getTags().catch(() => mockTags),
    api.getCategories().catch(() => [] as any),
    api.getArticles().catch(() => [] as any),
    api.getAbout().catch(() => null),
  ])

  // 热门
  if (hotRes.status === 'fulfilled') hotPosts.value = (hotRes.value as Article[]).slice(0, 3)
  // 标签
  if (tagRes.status === 'fulfilled') { tags.value = tagRes.value as Tag[]; stats.value.tags = tags.value.length }
  // 分类
  if (catRes.status === 'fulfilled') stats.value.categories = (catRes.value as any[]).length
  // 文章
  if (artRes.status === 'fulfilled') { const a = artRes.value as any; stats.value.articles = a?.total ?? a?.length ?? 0 }
  // 个人信息
  if (aboutRes.status === 'fulfilled' && aboutRes.value) {
    const a = aboutRes.value as any
    profile.value = { name: a.name || '小赵同学', avatar: a.avatar || '', title: a.title || '', github: a.github || '', email: a.email || '' }
  }
  sidebarLoading.value = false
})

/** 标签云随机取10个 */
const randomTags = computed(() => {
  const shuffled = [...tags.value].sort(() => Math.random() - 0.5)
  return shuffled.slice(0, 10)
})
</script>

<template>
  <aside class="sidebar">
    <template v-if="sidebarLoading">
      <div class="side-card" style="text-align:center;padding:40px;color:#ccc">加载中...</div>
    </template>
    <template v-else>
    <!-- Profile Card -->
    <div class="side-card info-card">
      <img v-if="profile.avatar" :src="profile.avatar" class="avatar-img" alt="" />
      <div v-else class="avatar-circle">{{ profile.name.charAt(0) }}</div>
      <h3 class="info-name">{{ profile.name }}</h3>
      <p class="info-tag">{{ profile.title || '技术博主' }}</p>
      <div class="info-stats">
        <div class="info-stat" @click="router.push({ name: 'Archive' })">
          <span class="stat-num">{{ stats.articles }}</span><span class="stat-label">文章</span>
        </div>
        <div class="info-stat" @click="router.push({ name: 'CategoryList' })">
          <span class="stat-num">{{ stats.categories }}</span><span class="stat-label">分类</span>
        </div>
        <div class="info-stat" @click="router.push({ name: 'TagList' })">
          <span class="stat-num">{{ stats.tags }}</span><span class="stat-label">标签</span>
        </div>
      </div>
      <div class="info-social">
        <a v-if="profile.github" :href="profile.github" target="_blank" class="social-link" title="GitHub">
          <svg viewBox="0 0 24 24" width="18" height="18" fill="currentColor"><path d="M12 .3a12 12 0 00-3.8 23.38c.6.12.83-.26.83-.57L9 21.07c-3.34.72-4.04-1.61-4.04-1.61-.55-1.39-1.34-1.76-1.34-1.76-1.08-.74.08-.73.08-.73 1.2.08 1.84 1.24 1.84 1.24 1.07 1.83 2.81 1.3 3.5 1 .1-.78.42-1.3.76-1.6-2.67-.3-5.47-1.33-5.47-5.93 0-1.31.47-2.38 1.24-3.22-.13-.3-.54-1.52.12-3.18 0 0 1-.33 3.3 1.23a11.5 11.5 0 016.02 0c2.28-1.56 3.29-1.23 3.29-1.23.66 1.66.25 2.88.12 3.18a4.65 4.65 0 011.23 3.22c0 4.61-2.81 5.63-5.48 5.93.43.37.81 1.1.81 2.22l-.01 3.29c0 .31.22.69.83.57A12 12 0 0012 .3"/></svg>
        </a>
        <a v-if="profile.email" :href="`mailto:${profile.email}`" class="social-link" title="Email">
          <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2"><rect width="20" height="16" x="2" y="4" rx="2"/><path d="m22 7-8.97 5.7a1.94 1.94 0 01-2.06 0L2 7"/></svg>
        </a>
      </div>
    </div>

    <!-- Hot Posts -->
    <div class="side-card">
      <h4 class="side-title">热门文章</h4>
      <div v-for="p in hotPosts" :key="p.id" class="hot-item" @click="router.push({ name: 'ArticleDetail', params: { id: p.id } })">
        <div class="hot-title">{{ p.title }}</div>
        <div class="hot-meta">{{ fmtDateTime(p.createdAt) }}</div>
      </div>
      <div v-if="!hotPosts.length" class="empty-hint">暂无数据</div>
    </div>

    <!-- Tags -->
    <div class="side-card">
      <h4 class="side-title">标签云</h4>
      <div class="tag-list">
        <span v-for="t in randomTags" :key="t.id" class="tag-item" @click="router.push({ name: 'TagArticles', params: { id: t.id } })">{{ t.name }}</span>
      </div>
    </div>
    </template>
  </aside>
</template>

<style scoped>
.avatar-img { width: 64px; height: 64px; border-radius: 50%; object-fit: cover; }
/* 保留原有样式 */
.sidebar { width: 280px; flex-shrink: 0; position: sticky; top: 74px; }
.side-card { background: var(--blog-card); border-radius: 12px; padding: 20px; margin-bottom: 16px; }
.info-card { text-align: center; }
.avatar-circle { width: 64px; height: 64px; border-radius: 50%; background: #303133; color: #fff; font-size: 26px; display: flex; align-items: center; justify-content: center; margin: 0 auto 12px; }
.info-name { font-size: 18px; margin: 0 0 4px; }
.info-tag { font-size: 13px; color: var(--blog-text3); margin: 0 0 16px; }
.info-stats { display: flex; justify-content: center; gap: 24px; margin-bottom: 16px; }
.info-stat { cursor: pointer; text-align: center; }
.stat-num { font-size: 18px; font-weight: 600; display: block; }
.stat-label { font-size: 12px; color: var(--blog-text3); }
.info-social { display: flex; justify-content: center; gap: 12px; }
.social-link { color: var(--blog-text2); transition: color .2s; }
.social-link:hover { color: var(--accent); }
.side-title { font-size: 15px; margin: 0 0 12px; padding-bottom: 8px; border-bottom: 1px solid var(--blog-border-light); }
.hot-item { cursor: pointer; padding: 6px 0; border-bottom: 1px solid var(--blog-border-light); }
.hot-item:last-child { border-bottom: none; }
.hot-title { font-size: 13px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.hot-meta { font-size: 12px; color: var(--blog-text3); margin-top: 2px; }
.tag-list { display: flex; flex-wrap: wrap; gap: 6px; }
.tag-item { cursor: pointer; padding: 2px 8px; border-radius: 4px; background: var(--blog-hover); font-size: 12px; }
.tag-item:hover { color: var(--accent); }
.empty-hint { font-size: 13px; color: var(--blog-text3); text-align: center; padding: 16px 0; }
</style>

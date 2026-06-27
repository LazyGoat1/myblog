<script setup lang="ts">
import { computed, onMounted, provide, ref, watch, nextTick } from 'vue'
import { fmtDateTime } from '../utils/format'
import { useRoute, useRouter } from 'vue-router'
import { NTag } from 'naive-ui'
import MarkdownRenderer from '../components/MarkdownRenderer.vue'
import CommentSection from '../components/CommentSection.vue'
import TableOfContents from '../components/TableOfContents.vue'
import type { Article, Category, Tag } from '../types'
import * as api from '../api'
import hljs from 'highlight.js'
import 'highlight.js/styles/atom-one-light.min.css'
import { articles as mockArticles, getCategoryById as mockCat, getTagById as mockTag, getPrevArticle as mockPrev, getNextArticle as mockNext } from '../mock/data'

const route = useRoute(); const router = useRouter()
const id = computed(() => route.params.id as string)

const article = ref<Article | null>(null)
const cat = ref<Category | null>(null)
const tagMap = ref<Map<string, Tag>>(new Map())
const prev = ref<Article | null>(null)
const next = ref<Article | null>(null)
const loading = ref(true)

async function loadArticle() {
  loading.value = true
  try {
    article.value = await api.getArticleById(id.value)
  } catch {
    article.value = mockArticles.find(a => a.id === id.value) || null
  }
  if (article.value) {
    const [catRes, prevRes, nextRes, ...tagResults] = await Promise.allSettled([
      api.getCategoryById(article.value!.categoryId).catch(() => mockCat(article.value!.categoryId)),
      api.getPrevArticle(article.value!.id).catch(() => mockPrev(article.value!)),
      api.getNextArticle(article.value.id).catch(() => mockNext(article.value!)),
      ...article.value.tagIds.map(tid => api.getTagById(tid).catch(() => mockTag(tid))),
    ])
    if (catRes.status === 'fulfilled') cat.value = catRes.value as any
    if (prevRes.status === 'fulfilled') prev.value = prevRes.value as any
    if (nextRes.status === 'fulfilled') next.value = nextRes.value as any
    article.value.tagIds.forEach((tid, i) => { if (tagResults[i]?.status === 'fulfilled') tagMap.value.set(tid, tagResults[i].value as any) })
  }
  loading.value = false
}

const heroTitle = ref('')
const heroMeta = ref('')
provide('heroTitle', heroTitle)
provide('heroMeta', heroMeta)

function updateHero() {
  if (!article.value) return
  heroTitle.value = article.value.title
  heroMeta.value = [fmtDateTime(article.value.createdAt), `${article.value.views} 阅读`].join(' · ')
  document.title = `${article.value.title} - 小赵同学的技术博客`
}

const tocRef = ref<InstanceType<typeof TableOfContents> | null>(null)
const htmlBody = ref<HTMLDivElement | null>(null)
/** 给代码块加上复制按钮 */
function injectCopyButtons() {
  document.querySelectorAll('.article-body pre').forEach((pre) => {
    if (pre.querySelector('.copy-btn')) return
    const btn = document.createElement('button')
    btn.className = 'copy-btn'
    btn.textContent = '复制'
    btn.onclick = async () => {
      const code = pre.querySelector('code')?.textContent || pre.textContent || ''
      try { await navigator.clipboard.writeText(code); btn.textContent = '已复制'; setTimeout(() => btn.textContent = '复制', 1500) }
      catch { /* ignore */ }
    }
    pre.appendChild(btn)
  })
}

/** 对 HTML 内容中的代码块应用 highlight.js */
function highlightCode() {
  if (!htmlBody.value) return
  htmlBody.value.querySelectorAll('pre code').forEach((el) => {
    delete (el as HTMLElement).dataset.highlighted
    hljs.highlightElement(el as HTMLElement)
  })
}

async function updateAll() {
  await loadArticle()
  updateHero()
  nextTick(() => {
    tocRef.value?.extractHeadings()
    highlightCode()
    injectCopyButtons()
  })
}

// 内容渲染完成后延迟高亮 + 复制按钮
watch(htmlBody, () => {
  setTimeout(() => { highlightCode(); injectCopyButtons() }, 50)
  setTimeout(() => { highlightCode(); injectCopyButtons() }, 200)
})

async function likeArticle(id: string) {
  try {
    const res = await api.likeArticle(id) as any
    if (article.value && res?.likes !== undefined) article.value.likes = res.likes
  } catch { /* ignore */ }
}

onMounted(updateAll)
watch(id, updateAll)
</script>

<template>
  <div v-if="article" class="article-layout">
    <!-- Left: main content -->
    <div class="article-main">
      <a class="back-link" @click="$router.back()"><i class="iconfont icon-arrow-left" /> 返回</a>
      <div class="content-card">
        <div class="article-top">
          <NTag v-if="cat" size="tiny" :bordered="false" @click="router.push({ name: 'CategoryArticles', params: { id: cat.id } })">{{ cat.name }}</NTag>
          <NTag v-for="tid in article.tagIds" :key="tid" size="tiny" :bordered="false" @click="router.push({ name: 'TagArticles', params: { id: tid } })">{{ tagMap.get(tid)?.name || '...' }}</NTag>
        </div>
        <h1 class="article-title">{{ article.title }}</h1>
        <div class="article-meta">
          <span>{{ fmtDateTime(article.createdAt) }}</span><span class="md">·</span>
          <span>{{ article.views }} 阅读</span>
        </div>
        <div class="article-body">
          <div v-if="article.content?.trimStart().startsWith('<')" ref="htmlBody" v-html="article.contentHtml" />
          <MarkdownRenderer v-else :content="article.content" />
        </div>
        <div class="article-stats"><span class="like-btn" @click="likeArticle(article.id)">👍 {{ article.likes }} 赞</span><span class="md">·</span><span>💬 {{ article.commentsCount }} 评论</span><span class="md">·</span><span>{{ article.views }} 阅读</span></div>
      </div>

      <div class="nav-row">
        <div v-if="prev" class="nav-card" @click="router.push({ name: 'ArticleDetail', params: { id: prev.id } })">
          <span class="nl">← 上一篇</span><span class="nt">{{ prev.title }}</span>
        </div>
        <div v-if="next" class="nav-card right" @click="router.push({ name: 'ArticleDetail', params: { id: next.id } })">
          <span class="nl">下一篇 →</span><span class="nt">{{ next.title }}</span>
        </div>
      </div>

      <CommentSection :article-id="article.id" />
    </div>

    <!-- Right: TOC sidebar -->
    <aside class="article-sidebar">
      <TableOfContents ref="tocRef" />
    </aside>
  </div>
  <div v-if="loading" class="empty">加载中...</div>
  <div v-else-if="!article" class="empty">文章不存在</div>
</template>

<style scoped>
.article-layout { display: flex; gap: 24px; align-items: flex-start; }
.article-main { flex: 1; min-width: 0; }
.article-sidebar { width: 240px; flex-shrink: 0; position: sticky; top: 74px; max-height: calc(100vh - 90px); overflow-y: auto; }

.back-link {
  display: inline-flex; align-items: center; gap: 4px;
  font-size: 13px; color: var(--blog-text3); cursor: pointer; margin-bottom: 12px;
  transition: color .15s;
}
.back-link:hover { color: var(--blog-text); }
.back-link .iconfont { font-size: 13px; }

.content-card { background: #fff; border-radius: 8px; border: 1px solid #ebeef5; padding: 28px 30px; margin-bottom: 16px; }
.article-top { display: flex; gap: 6px; margin-bottom: 14px; flex-wrap: wrap; }
.article-title { font-family: var(--blog-serif); font-size: 26px; font-weight: 700; margin: 0 0 12px; color: #303133; line-height: 1.4; }
.article-meta { font-size: 13px; color: #909399; display: flex; gap: 5px; margin-bottom: 20px; }
.md { color: #ddd; }
.article-stats { text-align: center; font-size: 13px; color: #b0b0b0; padding: 16px 0 0; border-top: 1px solid #f5f7fa; margin-top: 20px; display: flex; justify-content: center; gap: 5px; }

.nav-row { display: flex; gap: 16px; margin-bottom: 16px; }
.nav-card { flex: 1; min-width: 0; background: #fff; border-radius: 8px; padding: 14px 18px; border: 1px solid #ebeef5; cursor: pointer; transition: box-shadow .15s; }
.nav-card:hover { box-shadow: 0 2px 12px rgba(0,0,0,0.06); }
.nav-card.right { text-align: right; }
.nl { display: block; font-size: 12px; color: #b0b0b0; margin-bottom: 4px; }
.nt { font-size: 14px; color: #606266; display: block; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }

.empty { text-align: center; padding: 60px 0; color: #909399; }

@media (max-width: 960px) {
  .article-layout { flex-direction: column; }
  .article-sidebar { width: 100%; position: static; max-height: none; overflow-y: visible; }
	}
	@media (max-width: 640px) {
	  .content-card { padding: 16px 12px; }
	  .article-title { font-size: 20px; }
	  .article-meta { font-size: 12px; flex-wrap: wrap; }
	  .nav-row { flex-direction: column; gap: 8px; }
}
</style>

<style scoped>.article-body :deep(a) { color: var(--accent); } .article-body :deep(h2) { border-left: 3px solid var(--accent); padding-left: 12px; } .article-body :deep(blockquote) { border-left-color: var(--accent); }.nav-card:hover .nt { color: var(--accent); }
.back-link:hover { color: var(--accent); }
.like-btn { cursor:pointer; user-select:none; }
.like-btn:hover { opacity:0.7; }
</style>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { NPagination } from 'naive-ui'
import ArticleCard from '../components/ArticleCard.vue'
import AppSidebar from '../components/AppSidebar.vue'
import * as api from '../api'
import type { Article } from '../types'
import { articles as mockArticles } from '../mock/data'

const page = ref(1); const ps = 5
const total = ref(1)
const articles = ref<Article[]>([])
const loading = ref(true)

/** 服务端分页：后端排序置顶在前，每页固定5条 */
async function loadArticles() {
  loading.value = true
  try {
    const res = await api.getArticlesPaged(page.value, ps)
    articles.value = res.items ?? []
    total.value = res.totalPages
  } catch {
    articles.value = mockArticles.slice((page.value - 1) * ps, page.value * ps)
    total.value = Math.ceil(mockArticles.length / ps)
  }
  loading.value = false
  // 翻页后回到列表顶部
  window.scrollTo({ top: 0, behavior: 'smooth' })
}

watch(page, () => loadArticles())
loadArticles()
</script>

<template>
  <div class="home-layout">
    <div class="content-col">
      <div v-if="loading" class="empty">加载中...</div>
      <template v-else>
        <ArticleCard v-for="a in articles" :key="a.id" :article="a" />
        <div v-if="total > 1" class="pg">
          <NPagination :page="page" :page-count="total" @update:page="(p: number) => page = p" />
        </div>
        <div v-if="!articles.length" class="empty">暂无文章</div>
      </template>
    </div>
    <AppSidebar />
  </div>
</template>

<style scoped>
.home-layout { display: flex; gap: 24px; align-items: flex-start; }
.content-col { flex: 1; min-width: 0; }
.pg { display: flex; justify-content: center; padding: 20px 0 8px; }
.empty { text-align: center; padding: 60px 0; color: #909399; font-size: 14px; background: #fff; border-radius: 8px; border: 1px solid #ebeef5; }
@media (max-width: 960px) { .home-layout { flex-direction: column; } }
</style>

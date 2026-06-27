<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import ArticleList from '../components/ArticleList.vue'
import type { Article, Category } from '../types'
import * as api from '../api'
import { getCategoryById as mockCat, getArticlesByCategory as mockArticles } from '../mock/data'

const route = useRoute()
const cid = computed(() => route.params.id as string)
const cat = ref<Category | null>(null)
const list = ref<Article[]>([]); const loading = ref(true)
const page = ref(1)

async function load() {
  try { cat.value = await api.getCategoryById(cid.value) } catch { cat.value = mockCat(cid.value) || null }
  try { list.value = await api.getArticlesByCategory(cid.value) } catch { list.value = mockArticles(cid.value) }
  loading.value = false
}

onMounted(load)
watch(cid, load)
</script>
<template>
  <div v-if="cat">
    <router-link :to="{ name: 'CategoryList' }" class="back">← 全部分类</router-link>
    <h1 class="t">{{ cat.name }}</h1>
    <p class="s">{{ cat.description }} · {{ list.length }} 篇</p>
    <ArticleList :articles="list" :page="page" @update:page="page = $event" />
  </div>
  <div v-else class="empty">分类不存在</div>
</template>
<style scoped>
.back { font-size: 13px; color: #b0b0b0; text-decoration: none; display: inline-block; margin-bottom: 12px; }
.back:hover { color: #303133; }
.t { font-family: var(--blog-serif); font-size: 20px; font-weight: 700; color: #303133; margin: 0 0 4px; }
.s { font-size: 13px; color: #909399; margin: 0 0 24px; }
.empty { text-align: center; padding: 60px 0; color: #909399; }
</style>

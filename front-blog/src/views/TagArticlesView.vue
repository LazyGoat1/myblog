<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import ArticleList from '../components/ArticleList.vue'
import type { Article, Tag } from '../types'
import * as api from '../api'
import { getTagById as mockTag, getArticlesByTag as mockArticles } from '../mock/data'

const route = useRoute()
const tid = computed(() => route.params.id as string)
const tag = ref<Tag | null>(null)
const list = ref<Article[]>([]); 
const page = ref(1)

async function load() {
  try { tag.value = await api.getTagById(tid.value) } catch { tag.value = mockTag(tid.value) || null }
  try { list.value = await api.getArticlesByTag(tid.value) } catch { list.value = mockArticles(tid.value) }
}

onMounted(load)
watch(tid, load)
</script>
<template>
  <div v-if="tag">
    <router-link :to="{ name: 'TagList' }" class="back">← 全部标签</router-link>
    <h1 class="t"># {{ tag.name }}</h1>
    <p class="s">{{ list.length }} 篇</p>
    <ArticleList :articles="list" :page="page" @update:page="page = $event" />
  </div>
  <div v-else class="empty">标签不存在</div>
</template>
<style scoped>
.back { font-size: 13px; color: #b0b0b0; text-decoration: none; display: inline-block; margin-bottom: 12px; }
.back:hover { color: #303133; }
.t { font-family: var(--blog-serif); font-size: 20px; font-weight: 700; color: #303133; margin: 0 0 4px; }
.s { font-size: 13px; color: #909399; margin: 0 0 24px; }
.empty { text-align: center; padding: 60px 0; color: #909399; }
</style>

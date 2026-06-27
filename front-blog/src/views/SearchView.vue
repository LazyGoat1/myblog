<script setup lang="ts">
import {  ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import ArticleList from '../components/ArticleList.vue'
import type { Article } from '../types'
import * as api from '../api'
import { searchArticles as mockSearch } from '../mock/data'

const route = useRoute(); const router = useRouter()
const q = ref((route.query.q as string) || '')
const page = ref(1)
const results = ref<Article[]>([]); 


async function doSearch() {
  const v = q.value.trim()
  if (v) {
    router.push({ name: 'Search', query: { q: v } })
    try { results.value = await api.searchArticles(v) } catch { results.value = mockSearch(v) }
  }
}

// Load on mount if URL already has query
import { onMounted, watch } from 'vue'
onMounted(async () => {
  const v = (route.query.q as string) || ''
  if (v) {
    try { results.value = await api.searchArticles(v) } catch { results.value = mockSearch(v) }
  }
})
watch(() => route.query.q, async (v) => {
  const qv = (v as string) || ''
  if (qv) {
    try { results.value = await api.searchArticles(qv) } catch { results.value = mockSearch(qv) }
  } else {
    results.value = []
  }
})
</script>
<template>
  <div>
    <div class="bar"><input v-model="q" class="inp" placeholder="输入关键词..." @keyup.enter="doSearch" /><button class="btn" @click="doSearch">搜索</button></div>
    <div v-if="route.query.q"><p class="info">"{{ route.query.q }}" — {{ results.length }} 篇结果</p><ArticleList :articles="results" :page="page" @update:page="page = $event" /></div>
    <p v-else class="hint">输入关键词搜索</p>
  </div>
</template>
<style scoped>
.bar { display: flex; gap: 10px; margin-bottom: 24px; }
.inp { flex: 1; height: 42px; padding: 0 14px; border: 1px solid #e4e7ed; border-radius: 6px; font-size: 14px; background: #fff; outline: none; }
.inp:focus { border-color: #303133; }
.btn { height: 42px; padding: 0 20px; background: #303133; color: #fff; border: none; border-radius: 6px; font-size: 14px; cursor: pointer; }
.btn:hover { background: #000; }
.info { font-size: 13px; color: #909399; margin: 0 0 20px; }
.hint { text-align: center; padding: 60px 0; color: #b0b0b0; }
</style>

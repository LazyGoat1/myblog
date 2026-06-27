<script setup lang="ts">
import { computed } from 'vue'
import { NPagination } from 'naive-ui'
import ArticleCard from './ArticleCard.vue'
import type { Article } from '../types'

const props = withDefaults(defineProps<{ articles: Article[]; page?: number; pageSize?: number }>(), { page: 1, pageSize: 5 })
const emit = defineEmits<{ (e: 'update:page', p: number): void }>()
function goPage(p: number) { emit('update:page', p); window.scrollTo({ top: 0, behavior: 'smooth' }) }
const total = computed(() => Math.max(1, Math.ceil(props.articles.length / props.pageSize)))
const paged = computed(() => {
  const s = (props.page - 1) * props.pageSize
  return props.articles.slice(s, s + props.pageSize)
})
</script>

<template>
  <div>
    <template v-if="articles.length">
      <ArticleCard v-for="a in paged" :key="a.id" :article="a" />
      <div v-if="total > 1" class="pg"><NPagination :page="page" :page-count="total" @update:page="goPage" /></div>
    </template>
    <div v-else class="empty">暂无文章</div>
  </div>
</template>

<style scoped>
.pg { display: flex; justify-content: center; padding: 20px 0 8px; }
.empty { text-align: center; padding: 60px 0; color: #909399; font-size: 14px; background: #fff; border-radius: 8px; border: 1px solid #ebeef5; }
</style>

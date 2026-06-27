<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import type { Category } from '../types'
import * as api from '../api'
import { categories as mockCategories, getCategoryArticleCount as mockCount } from '../mock/data'

const router = useRouter()
const categories = ref<Category[]>([])
const counts = ref<Record<string, number>>({})

onMounted(async () => {
  try { categories.value = await api.getCategories() } catch { categories.value = mockCategories }
  for (const cat of categories.value) {
    try { counts.value[cat.id] = await api.getCategoryArticleCount(cat.id) } catch { counts.value[cat.id] = mockCount(cat.id) }
  }
})
</script>
<template>
  <div>
    <div class="grid">
      <div v-for="cat in categories" :key="cat.id" class="cat-card" @click="router.push({ name: 'CategoryArticles', params: { id: cat.id } })">
        <h3 class="cn">{{ cat.name }}</h3>
        <p class="cd">{{ cat.description }}</p>
        <span class="cc">{{ counts[cat.id] || 0 }} 篇文章</span>
      </div>
    </div>
  </div>
</template>
<style scoped>
.grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(240px, 1fr)); gap: 14px; }
.cat-card { background: #fff; border-radius: 8px; padding: 20px; border: 1px solid #ebeef5; cursor: pointer; transition: box-shadow .15s; }
.cat-card:hover { box-shadow: 0 4px 16px rgba(0,0,0,0.06); }
.cn { font-size: 16px; font-weight: 650; color: #303133; margin: 0 0 6px; }
.cd { font-size: 13px; color: #909399; margin: 0 0 10px; line-height: 1.5; display: -webkit-box; -webkit-line-clamp: 2; -webkit-box-orient: vertical; overflow: hidden; }
.cc { font-size: 12px; color: #b0b0b0; }


.cat-card:hover .cn { color: var(--accent); }

</style>
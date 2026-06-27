<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import type { Tag } from '../types'
import * as api from '../api'
import { tags as mockTags, getTagArticleCount as mockCount } from '../mock/data'

const router = useRouter()
const tags = ref<Tag[]>([])
const counts = ref<Record<string, number>>({})

onMounted(async () => {
  try { tags.value = await api.getTags() } catch { tags.value = mockTags }
  for (const t of tags.value) {
    try { counts.value[t.id] = await api.getTagArticleCount(t.id) } catch { counts.value[t.id] = mockCount(t.id) }
  }
})
</script>
<template>
  <div class="tags">
    <span v-for="t in tags" :key="t.id" class="tag" @click="router.push({ name: 'TagArticles', params: { id: t.id } })">{{ t.name }} ({{ counts[t.id] || 0 }})</span>
  </div>
</template>
<style scoped>
.tags { display: flex; flex-wrap: wrap; gap: 10px; }
.tag { background: #fff; padding: 6px 16px; border-radius: 6px; border: 1px solid #ebeef5; font-size: 13px; color: #606266; cursor: pointer; transition: all .15s; }
.tag:hover { color: #303133; border-color: #303133; background: #f5f7fa; }


.tag:hover { color: var(--accent); border-color: var(--accent); }

</style>
<script setup lang="ts">
import { ref } from "vue";
import { onMounted } from 'vue';
import ArticleList from '../components/ArticleList.vue'
import type { Article } from '../types'
import * as api from '../api'
import { getPopularArticles as mockPopular } from '../mock/data'

const list = ref<Article[]>([])
const page = ref(1)

onMounted(async () => {
  try { list.value = await api.getPopularArticles() } catch { list.value = mockPopular() }
})
</script>
<template>
  <ArticleList :articles="list" :page="page" @update:page="page = $event" />
</template>

.popular-item:hover .popular-title { color: var(--accent); }

<style scoped>

</style>

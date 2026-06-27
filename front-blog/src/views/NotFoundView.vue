<script setup lang="ts">
import { useRouter } from 'vue-router'
const router = useRouter()
</script>
<template>
  <div class="nf"><h1>404</h1><p>页面未找到</p><button class="btn" @click="router.push('/')">返回首页</button></div>
</template>
<style scoped>
.nf { text-align: center; padding: 80px 0; }
.nf h1 { font-size: 64px; font-weight: 800; color: #303133; margin: 0 0 8px; font-family: var(--blog-serif); }
.nf p { font-size: 15px; color: #909399; margin: 0 0 24px; }
.btn { background: #303133; color: #fff; border: none; padding: 10px 26px; border-radius: 6px; font-size: 14px; cursor: pointer; }
.btn:hover { background: #000; }
</style>

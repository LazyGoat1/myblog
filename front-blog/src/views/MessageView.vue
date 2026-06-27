<script setup lang="ts">
import { ref, onMounted, provide } from 'vue'
import { fmtDateTime } from '../utils/format'
import type { Message } from '../types'
import * as api from '../api'
import { messages as mockMessages } from '../mock/data'

const loading = ref(true)
const messages = ref<Message[]>([])
/** 图片预览弹窗 */
const previewImage = ref<string | null>(null)

const heroTitle = ref(''); const heroMeta = ref('')
provide('heroTitle', heroTitle); provide('heroMeta', heroMeta)
onMounted(async () => {
  try { messages.value = await api.getMessages() } catch { messages.value = mockMessages }
  loading.value = false; heroTitle.value = '碎碎念'; heroMeta.value = `${messages.value.length} 条碎碎念`
})
</script>

<template>
  <div class="msg-page">
    <div v-if="messages.length" class="msg-list">
      <div v-for="m in messages" :key="m.id" class="msg-item">
        <div class="msg-mood">{{ m.mood || '💬' }}</div>
        <div class="msg-body">
          <!-- 富文本渲染 -->
          <div class="msg-content" v-html="m.content" @click="(e) => { const t = e.target as HTMLElement; if (t.tagName === 'IMG') previewImage = (t as HTMLImageElement).src }" />
          <span class="msg-date">{{ fmtDateTime(m.createdAt) }}</span>
        </div>
      </div>
    </div>
    <div v-if="loading" class="empty">加载中...</div>
    <div v-else-if="!messages.length" class="empty">暂无碎碎念</div>
  </div>

  <!-- 图片预览弹窗 -->
  <Teleport to="body">
    <div v-if="previewImage" class="img-preview-overlay" @click="previewImage = null">
      <img :src="previewImage" class="img-preview" @click.stop />
    </div>
  </Teleport>
</template>

<style scoped>
.msg-list { display: flex; flex-direction: column; gap: 14px; }
.msg-item {
  display: flex; gap: 14px; align-items: flex-start;
  background: var(--blog-card); border-radius: 8px; padding: 18px 20px;
  border: 1px solid var(--blog-border-light);
  transition: box-shadow .15s;
}
.msg-item:hover { box-shadow: 0 2px 12px rgba(0,0,0,0.04); }
.msg-mood { font-size: 28px; flex-shrink: 0; line-height: 1; }
.msg-body { flex: 1; min-width: 0; }
.msg-content { font-size: 14px; color: var(--blog-text); margin: 0 0 10px; line-height: 1.75; white-space: pre-wrap; word-break: break-word; }
.msg-date { font-size: 12px; color: var(--blog-text3); }
.empty { text-align: center; padding: 60px 0; color: var(--blog-text3); }

/* 图片网格 */
.msg-images { display: grid; gap: 6px; margin-bottom: 10px; border-radius: 8px; overflow: hidden; }
.img-1 { grid-template-columns: 1fr; }
.img-2,.img-4 { grid-template-columns: 1fr 1fr; }
.img-3,.img-5,.img-6,.img-7,.img-8,.img-9 { grid-template-columns: repeat(3, 1fr); }
.msg-img { width: 100%; height: 160px; object-fit: cover; border-radius: 6px; cursor: pointer; transition: opacity .15s; }
.img-1 .msg-img { height: auto; max-height: 480px; object-fit: contain; background: #f5f5f5; }
.msg-img:hover { opacity: 0.9; }

/* 预览弹窗 */
.img-preview-overlay {
  position: fixed; inset: 0; z-index: 1000;
  background: rgba(0,0,0,0.9); display: flex; align-items: center; justify-content: center;
  cursor: pointer;
}
.img-preview { max-width: 95vw; max-height: 95vh; object-fit: contain; border-radius: 4px; }
</style>

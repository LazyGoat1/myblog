<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import { NButton, NInput } from 'naive-ui'
import type { Comment } from '../types'
import * as api from '../api'
import { getCommentsByArticleId as mockComments } from '../mock/data'
import { fmtDateTime } from '../utils/format'

const props = defineProps<{ articleId: string }>()
const comments = ref<Comment[]>([])
const author = ref('')
const content = ref('')
const posting = ref(false)

async function load() {
  try { comments.value = await api.getComments(props.articleId) } catch { comments.value = mockComments(props.articleId) }
}

async function handlePost() {
  if (!author.value.trim() || !content.value.trim()) return
  posting.value = true
  try {
    await api.postComment({ articleId: props.articleId, author: author.value.trim(), content: content.value.trim(), avatar: '' })
    content.value = ''
    load()
  } catch { /* ignore */ }
  finally { posting.value = false }
}

onMounted(load)
watch(() => props.articleId, load)
</script>

<template>
  <div class="comments-card">
    <h3 class="ct">评论 ({{ comments.length }})</h3>
    <div class="input-area">
      <div class="ir"><div class="av">{{ author ? author[0] : '?' }}</div><NInput v-model:value="author" placeholder="你的昵称" style="width:140px;margin-right:8px" /><NInput v-model:value="content" type="textarea" placeholder="写下评论..." :autosize="{ minRows: 2, maxRows: 4 }" /></div>
      <div class="submit-row"><NButton type="primary" size="small" :disabled="!author.trim() || !content.trim()" :loading="posting" @click="handlePost">发布评论</NButton></div>
    </div>
    <div v-if="comments.length">
      <div v-for="c in comments" :key="c.id" class="ci">
        <div class="cav">{{ c.author[0] }}</div>
        <div class="cbd">
          <div class="chd"><span class="cau">{{ c.author }}</span><span class="ctm">{{ fmtDateTime(c.createdAt) }}</span></div>
          <p class="ctxt">{{ c.content }}</p>
        </div>
      </div>
    </div>
    <p v-else class="nc">暂无评论</p>
  </div>
</template>

<style scoped>
.comments-card { background:#fff; border-radius:8px; border:1px solid #ebeef5; padding:24px; }
.ct { font-size:15px; font-weight:650; color:#303133; margin:0 0 16px; }
.input-area { margin-bottom:20px; }
.ir { display:flex; gap:10px; align-items:flex-start; flex-wrap:wrap; }
.av { width:32px;height:32px;border-radius:50%;background:#f5f7fa;display:flex;align-items:center;justify-content:center;font-size:13px;color:#909399;flex-shrink:0; }
.submit-row { display:flex; justify-content:flex-end; margin-top:10px; }
.ci { display:flex; gap:10px; padding:14px 0; border-bottom:1px solid #f5f7fa; }
.cav { width:32px;height:32px;border-radius:50%;background:#303133;color:#fff;display:flex;align-items:center;justify-content:center;font-size:13px;font-weight:600;flex-shrink:0; }
.cbd { flex:1; min-width:0; }
.chd { margin-bottom:4px; }
.cau { font-size:13px; font-weight:600; color:#606266; margin-right:8px; }
.ctm { font-size:12px; color:#b0b0b0; }
.ctxt { margin:0; font-size:14px; line-height:1.6; color:#606266; }
.cact { margin-top:6px; display:flex; gap:4px; }
.nc { text-align:center; color:#b0b0b0; font-size:14px; padding:16px 0; }
</style>

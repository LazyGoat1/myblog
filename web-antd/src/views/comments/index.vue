<script setup lang="ts">
import { ref } from 'vue';
import { message } from 'ant-design-vue';
import { getComments, deleteComment, type CommentDto } from '@/api/comment';
import dayjs from 'dayjs';

const loading = ref(false);
const list = ref<CommentDto[]>([]);
const articleId = ref('');

const columns = [{ title: '评论者', dataIndex: 'author', key: 'author', width: 120 },{ title: '内容', dataIndex: 'content', key: 'content', ellipsis: true },{ title: '文章ID', dataIndex: 'articleId', key: 'articleId', width: 80 },{ title: '时间', dataIndex: 'createdAt', key: 'createdAt', width: 150, customRender: ({ text }: any) => text ? dayjs(text).format('MM-DD HH:mm:ss') : '' },{ title: '操作', key: 'action', width: 80 }];

async function loadData() {
  if (!articleId.value) { message.warning('请输入文章ID'); return; }
  loading.value = true; try { list.value = await getComments(articleId.value); } finally { loading.value = false; }
}
async function handleDelete(id: string) { await deleteComment(id); message.success('已删除'); loadData(); }
</script>

<template>
  <div>
    <div style="margin-bottom:16px"><a-space><a-input v-model:value="articleId" placeholder="输入文章ID" style="width:280px" allow-clear @press-enter="loadData" /><a-button type="primary" @click="loadData">查询评论</a-button></a-space></div>
    <a-table :columns="columns" :data-source="list" :loading="loading" row-key="id">
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'action'">
          <a-popconfirm title="确认删除？" @confirm="handleDelete(record.id)">
            <a-button size="small" danger>删除</a-button>
          </a-popconfirm>
        </template>
      </template>
    </a-table>
  </div>
</template>

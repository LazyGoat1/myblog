<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue';
import { message } from 'ant-design-vue';
import { getMessages, createMessage, deleteMessage, type MessageDto } from '@/api/message';
import TinyEditor from '@/components/TinyEditor.vue';
import dayjs from 'dayjs';

const loading = ref(false); const list = ref<MessageDto[]>([]);
const modalVisible = ref(false);
const form = reactive({ content: '', mood: '' });

const columns = [
  { title: '心情', dataIndex: 'mood', key: 'mood', width: 70 },
  { title: '内容', dataIndex: 'content', key: 'content', ellipsis: true,
    customRender: ({ text }: any) => text?.replace(/<[^>]+>/g, '').slice(0, 80) || '' },
  { title: '时间', dataIndex: 'createdAt', key: 'createdAt', width: 140,
    customRender: ({ text }: any) => text ? dayjs(text).format('MM-DD HH:mm') : '' },
  { title: '操作', key: 'action', width: 80 },
];

async function loadData() { loading.value = true; try { list.value = await getMessages(); } finally { loading.value = false; } }
function openCreate() { form.content = ''; form.mood = ''; modalVisible.value = true; }
async function handleSubmit() { await createMessage(form); message.success('发布成功'); modalVisible.value = false; loadData(); }
async function handleDelete(id: string) { await deleteMessage(id); message.success('已删除'); loadData(); }
onMounted(loadData);
</script>

<template>
  <div>
    <div style="margin-bottom:16px;display:flex;justify-content:flex-end">
      <a-button type="primary" @click="openCreate">发布新说说</a-button>
    </div>
    <a-table :columns="columns" :data-source="list" :loading="loading" row-key="id" size="middle">
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'action'">
          <a-popconfirm title="确认删除？" @confirm="handleDelete(record.id)">
            <a-button size="small" danger>删除</a-button>
          </a-popconfirm>
        </template>
      </template>
    </a-table>

    <a-modal v-model:open="modalVisible" title="发布碎碎念" :width="700" @ok="handleSubmit" ok-text="发布">
      <a-form :model="form" layout="vertical">
        <a-form-item label="心情（可选）">
          <a-input v-model:value="form.mood" placeholder="😊 😢 🎉 ..." style="width:200px" />
        </a-form-item>
        <a-form-item label="内容" required>
          <TinyEditor v-model="form.content" placeholder="今天想说点什么..." />
        </a-form-item>
      </a-form>
    </a-modal>
  </div>
</template>

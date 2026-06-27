<script setup lang="ts">
/** 回收站管理 */
import { onMounted, reactive, ref } from 'vue';
import { message } from 'ant-design-vue';
/* @ts-ignore */
import { UndoOutlined, DeleteOutlined } from '@ant-design/icons-vue';
import { getTrashArticles, restoreArticle, permanentDeleteArticle, type ArticleDto, type PagedResult } from '@/api/article';
import dayjs from 'dayjs';

const loading = ref(false);
const list = ref<ArticleDto[]>([]);
const total = ref(0);
const query = reactive({ page: 1, pageSize: 10 });

const columns = [
  { title: '标题', dataIndex: 'title', key: 'title', ellipsis: true },
  { title: '分类', dataIndex: 'categoryName', key: 'categoryName', width: 100 },
  { title: '删除时间', dataIndex: 'deletedAt', key: 'deletedAt', width: 140,
    customRender: ({ text }: any) => text ? dayjs(text).format('MM-DD HH:mm') : '-' },
  { title: '操作', key: 'action', width: 180 },
];

async function loadData() {
  loading.value = true;
  try {
    const res: PagedResult<ArticleDto> = await getTrashArticles({ page: query.page, pageSize: query.pageSize });
    list.value = res.items; total.value = res.total;
  } finally { loading.value = false; }
}

async function handleRestore(id: string) { await restoreArticle(id); message.success('已恢复'); loadData(); }
async function handleDelete(id: string) { await permanentDeleteArticle(id); message.success('已永久删除'); loadData(); }

onMounted(loadData);
</script>

<template>
  <div>
    <div class="trash-notice">
      回收站中的文章可恢复，永久删除后不可找回
    </div>
    <a-table :columns="columns" :data-source="list" :loading="loading" row-key="id"
      :pagination="{ current: query.page, pageSize: query.pageSize, total, showTotal: (t: number) => `共 ${t} 篇` }"
      @change="(p: any) => { query.page = p.current; query.pageSize = p.pageSize; loadData(); }">
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'action'">
          <a-space>
            <a-popconfirm title="确定恢复？" @confirm="handleRestore(record.id)">
              <a-button size="small" style="color:#10b981"><UndoOutlined /> 恢复</a-button>
            </a-popconfirm>
            <a-popconfirm title="永久删除无法恢复！" @confirm="handleDelete(record.id)">
              <a-button size="small" danger><DeleteOutlined /> 彻底删除</a-button>
            </a-popconfirm>
          </a-space>
        </template>
      </template>
    </a-table>
  </div>
</template>

<style scoped>
.trash-notice { padding: 10px 16px; margin-bottom: 16px; background: #fff7e6; border: 1px solid #ffd591; border-radius: 6px; color: #ad6800; font-size: 13px; }
</style>

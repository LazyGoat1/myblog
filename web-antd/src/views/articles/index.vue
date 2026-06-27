<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue';
import { useRouter } from 'vue-router';
import { message } from 'ant-design-vue';
/* @ts-ignore */
/* @ts-ignore */
import { PlusOutlined, SearchOutlined, DeleteOutlined, UndoOutlined } from '@ant-design/icons-vue';
import { getArticles, deleteArticle, restoreArticle, permanentDeleteArticle, type ArticleDto, type PagedResult } from '@/api/article';
import { getCategories, type CategoryDto } from '@/api/category';
import dayjs from 'dayjs';

const router = useRouter();
const loading = ref(false);
const list = ref<ArticleDto[]>([]);
const total = ref(0);
const categories = ref<CategoryDto[]>([]);
const query = reactive({ search: '', categoryId: '', page: 1, pageSize: 10 });

const columns = [
  { title: '标题', dataIndex: 'title', key: 'title', ellipsis: true },
  { title: '分类', dataIndex: 'categoryName', key: 'categoryName', width: 120 },
  { title: '浏览量', dataIndex: 'views', key: 'views', width: 100 },
  { title: '评论', dataIndex: 'commentsCount', key: 'commentsCount', width: 100 },
  { title: '时间', dataIndex: 'createdAt', key: 'createdAt', width: 160, customRender: ({ text }: any) => text ? dayjs(text).format('MM-DD HH:mm') : '' },
  { title: '操作', key: 'action', width: 180 },
];

async function loadData() {
  loading.value = true;
  try {
    const res: PagedResult<ArticleDto> = await getArticles({ search: query.search, categoryId: query.categoryId || undefined, page: query.page, pageSize: query.pageSize });
    list.value = res.items; total.value = res.total;
  } finally { loading.value = false; }
}

async function handleDelete(id: string) { await deleteArticle(id); message.success('已移入回收站'); loadData(); }
async function handleRestore(id: string) { await restoreArticle(id); message.success('已恢复'); loadData(); }
async function handlePermanentDelete(id: string) { await permanentDeleteArticle(id); message.success('已永久删除'); loadData(); }

onMounted(async () => { categories.value = await getCategories(); loadData(); });
</script>

<template>
  <div>
    <div style="margin-bottom:16px;display:flex;gap:12px;flex-wrap:wrap">
      <a-input v-model:value="query.search" placeholder="搜索..." allow-clear style="width:140px" @press-enter="loadData" />
      <a-select v-model:value="query.categoryId" placeholder="全部分类" allow-clear style="width:120px" @change="loadData"><a-select-option v-for="c in categories" :key="c.id" :value="c.id">{{ c.name }}</a-select-option></a-select>
      <a-button type="primary" @click="loadData"><SearchOutlined /></a-button>
      <a-button type="primary" @click="router.push('/articles/create')" style="margin-left:auto"><PlusOutlined /> 写文章</a-button>
    </div>
    <a-table :columns="columns" :data-source="list" :loading="loading" row-key="id"
      :pagination="{ current: query.page, pageSize: query.pageSize, total, showSizeChanger: true, showTotal: (t: number) => `共 ${t} 篇` }"
      @change="(p: any) => { query.page = p.current; query.pageSize = p.pageSize; loadData(); }">
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'action'">
          <a-space>
            <a-button size="small" @click="router.push(`/articles/${record.id}/edit`)">编辑</a-button>
            <a-popconfirm title="删除后移入回收站" @confirm="handleDelete(record.id)">
              <a-button size="small" danger>删除</a-button>
            </a-popconfirm>
          </a-space>
        </template>
        <template v-if="column.key === 'isPinned'"><a-tag v-if="record.isPinned" color="orange">置顶</a-tag></template>
      </template>
    </a-table>
  </div>
</template>




<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue';
import { message } from 'ant-design-vue';
/* @ts-ignore */
import { SearchOutlined } from '@ant-design/icons-vue';
import { getCategories, createCategory, updateCategory, deleteCategory, type CategoryDto } from '@/api/category';

const loading = ref(false);
const list = ref<CategoryDto[]>([]);
const allData = ref<CategoryDto[]>([]);
const searchText = ref('');
const modalVisible = ref(false);
const isEdit = ref(false);
const form = reactive({ id: '', name: '', description: '' });

const columns = [{ title: '名称', dataIndex: 'name', key: 'name' },{ title: 'Slug', dataIndex: 'slug', key: 'slug' },{ title: '描述', dataIndex: 'description', key: 'description' },{ title: '文章数', dataIndex: 'articleCount', key: 'articleCount', width: 80 },{ title: '操作', key: 'action', width: 140 }];

async function loadData() { loading.value = true; try { allData.value = await getCategories(); filterList(); } finally { loading.value = false; } }
function filterList() { const s = searchText.value.toLowerCase(); list.value = s ? allData.value.filter(c => c.name.toLowerCase().includes(s) || c.description.toLowerCase().includes(s)) : allData.value; }
function openCreate() { isEdit.value = false; form.id = ''; form.name = ''; form.description = ''; modalVisible.value = true; }
function openEdit(r: CategoryDto) { isEdit.value = true; form.id = r.id; form.name = r.name; form.description = r.description; modalVisible.value = true; }
async function handleSubmit() {
  if (isEdit.value) { await updateCategory(form.id, { name: form.name, description: form.description }); message.success('更新成功'); }
  else { await createCategory({ name: form.name, description: form.description }); message.success('创建成功'); }
  modalVisible.value = false; loadData();
}
async function handleDelete(id: string) { await deleteCategory(id); message.success('已删除'); loadData(); }
onMounted(loadData);
</script>

<template>
  <div>
    <div style="margin-bottom:16px;display:flex;gap:12px">
      <a-input v-model:value="searchText" placeholder="搜索分类..." allow-clear style="width:240px" @press-enter="filterList">
        <template #prefix><SearchOutlined /></template>
      </a-input>
      <a-button type="primary" @click="filterList"><SearchOutlined /> 搜索</a-button>
      <a-button type="primary" @click="openCreate" style="margin-left:auto">添加分类</a-button>
    </div>
    <a-table :columns="columns" :data-source="list" :loading="loading" row-key="id">
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'action'">
          <a-space>
            <a-button size="small" @click="openEdit(record)">编辑</a-button>
            <a-popconfirm title="确认删除？" @confirm="handleDelete(record.id)">
              <a-button size="small" danger>删除</a-button>
            </a-popconfirm>
          </a-space>
        </template>
      </template>
    </a-table>
    <a-modal v-model:open="modalVisible" :title="isEdit ? '编辑分类' : '添加分类'" @ok="handleSubmit">
      <a-form :model="form" layout="vertical">
        <a-form-item label="名称" required><a-input v-model:value="form.name" placeholder="分类名称" /></a-form-item>
        <a-form-item label="描述"><a-textarea v-model:value="form.description" :rows="3" placeholder="分类描述" /></a-form-item>
      </a-form>
    </a-modal>
  </div>
</template>

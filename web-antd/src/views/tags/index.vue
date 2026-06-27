<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { message } from 'ant-design-vue';
/* @ts-ignore */
import { PlusOutlined } from '@ant-design/icons-vue';
import { getTags, createTag, updateTag, deleteTag, type TagDto } from '@/api/tag';

const loading = ref(false);
const tags = ref<TagDto[]>([]);
const inputVisible = ref(false);
const editId = ref('');
const inputValue = ref('');

/** 预设颜色 */
const colors = ['purple', 'blue', 'green', 'orange', 'pink', 'teal', 'cyan', 'magenta', 'gold', 'lime', 'red', 'geekblue'];

function randomColor() { return colors[Math.floor(Math.random() * colors.length)]; }

async function loadData() { loading.value = true; try { tags.value = await getTags(); } finally { loading.value = false; } }

/** 显示输入框 */
function showInput() { inputVisible.value = true; }

/** 确认添加 */
async function handleAdd() {
  if (!inputValue.value.trim()) { inputVisible.value = false; return; }
  await createTag({ name: inputValue.value.trim() });
  message.success(`标签「${inputValue.value}」已添加`);
  inputValue.value = '';
  inputVisible.value = false;
  loadData();
}

/** 双击编辑 */
function handleEdit(tag: TagDto) {
  editId.value = tag.id;
  inputValue.value = tag.name;
}

/** 确认编辑 */
async function handleEditConfirm(id: string) {
  if (!inputValue.value.trim()) { editId.value = ''; return; }
  await updateTag(id, { name: inputValue.value.trim() });
  message.success('已更新');
  editId.value = '';
  inputValue.value = '';
  loadData();
}

/** 删除标签 */
async function handleDelete(id: string) { await deleteTag(id); message.success('已删除'); loadData(); }

onMounted(loadData);
</script>

<template>
  <div>
    <h3 style="margin-bottom:24px">标签管理</h3>

    <div style="display:flex;flex-wrap:wrap;gap:12px;align-items:center;min-height:60px;padding:20px;background:#fafafa;border-radius:8px;border:1px dashed #e8e8e8">
      <!-- 已有标签 -->
      <template v-for="tag in tags" :key="tag.id">
        <a-popconfirm v-if="editId !== tag.id" title="确定删除?" @confirm="handleDelete(tag.id)">
          <a-tag :color="randomColor()" closable style="font-size:15px;padding:6px 14px;border-radius:6px;cursor:pointer" @close.prevent @dblclick="handleEdit(tag)">
            {{ tag.name }}
            <span style="color:#999;font-size:12px;margin-left:4px">{{ tag.articleCount }}</span>
          </a-tag>
        </a-popconfirm>
        <!-- 编辑态 -->
        <a-input
          v-else
          v-model:value="inputValue"
          size="small"
          style="width:140px"
          @blur="handleEditConfirm(tag.id)"
          @press-enter="handleEditConfirm(tag.id)"
        />
      </template>

      <!-- 新增输入框 -->
      <a-input
        v-if="inputVisible"
        v-model:value="inputValue"
        ref="inputRef"
        size="small"
        style="width:140px"
        placeholder="新标签名"
        @blur="handleAdd"
        @press-enter="handleAdd"
      />

      <!-- 添加按钮 -->
      <a-button v-else type="dashed" @click="showInput"><PlusOutlined /> 添加标签</a-button>
    </div>
  </div>
</template>

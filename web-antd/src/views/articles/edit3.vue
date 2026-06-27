<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { message } from 'ant-design-vue';
import { FileImageOutlined } from '@ant-design/icons-vue';
import { createArticle, updateArticle, getArticleAdmin, type ArticleRequest } from '@/api/article';
import { getCategories, type CategoryDto } from '@/api/category';
import { getTags, type TagDto } from '@/api/tag';
import TinyEditor from '@/components/TinyEditor.vue';

const route = useRoute(); const router = useRouter();
const loading = ref(false); const isEdit = ref(false);
const categories = ref<CategoryDto[]>([]); const tags = ref<TagDto[]>([]);
const token = ref(localStorage.getItem('accessToken') || '');

const form = reactive<ArticleRequest>({
  title: '', excerpt: '', content: '', cover: '',
  categoryId: '', tagIds: [], isPinned: false, isFeatured: false, isPublished: true, keywords: [],
});

function handleCoverUpload(info: any) {
  if (info.file.status === 'done') { const u = info.file.response?.data?.url; if (u) form.cover = u; }
  if (info.file.status === 'error') message.error('上传失败');
}

async function handleSubmit() {
  loading.value = true;
  try {
    if (isEdit.value) { await updateArticle(route.params.id as string, form); message.success('更新成功'); }
    else { await createArticle(form); message.success('发布成功'); }
    router.push('/articles');
  } finally { loading.value = false; }
}

onMounted(async () => {
  [categories.value, tags.value] = await Promise.all([getCategories(), getTags()]);
  const id = route.params.id as string;
  if (id) {
    isEdit.value = true;
    const a = await getArticleAdmin(id);
    Object.assign(form, { ...a, cover: a.cover || '', tagIds: a.tagIds || [] });
  }
});
</script>

<template>
  <div>
    <a-form :model="form" layout="vertical">
      <a-form-item label="标题" required><a-input v-model:value="form.title" size="large" placeholder="文章标题" /></a-form-item>
      <a-row :gutter="16">
        <a-col :span="12">
          <a-form-item label="分类" required><a-select v-model:value="form.categoryId" placeholder="选择分类"><a-select-option v-for="c in categories" :key="c.id" :value="c.id">{{ c.name }}</a-select-option></a-select></a-form-item>
        </a-col>
        <a-col :span="12">
          <a-form-item label="标签"><a-select v-model:value="form.tagIds" mode="multiple" placeholder="选择标签"><a-select-option v-for="t in tags" :key="t.id" :value="t.id">{{ t.name }}</a-select-option></a-select></a-form-item>
        </a-col>
      </a-row>
      <a-form-item label="摘要"><a-input v-model:value="form.excerpt" placeholder="留空自动提取" /></a-form-item>
      <a-form-item label="封面图片">
        <div style="display:flex;gap:12px">
          <a-upload name="file" action="/api/upload/image" :headers="{ Authorization: `Bearer ${token}` }" :show-upload-list="false" @change="handleCoverUpload">
            <a-button><FileImageOutlined /> 上传</a-button>
          </a-upload>
          <a-input v-model:value="form.cover" placeholder="或输入URL" style="flex:1" />
        </div>
        <img v-if="form.cover" :src="form.cover" style="max-height:120px;border-radius:6px;margin-top:8px;border:1px solid #eee" />
      </a-form-item>
      <div style="display:flex;gap:20px;margin-bottom:16px">
        <a-space><span>置顶</span><a-switch v-model:checked="form.isPinned" size="small" /></a-space>
        <a-space><span>精选</span><a-switch v-model:checked="form.isFeatured" size="small" /></a-space>
        <a-space><span>发布</span><a-switch v-model:checked="form.isPublished" size="small" /></a-space>
      </div>

      <a-form-item label="正文" required style="min-height:500px">
        <TinyEditor v-model="form.content" placeholder="开始写作..." />
      </a-form-item>

      <a-form-item style="margin-top:16px">
        <a-space>
          <a-button type="primary" :loading="loading" @click="handleSubmit">{{ isEdit ? '保存修改' : '发布文章' }}</a-button>
          <a-button @click="router.push('/articles')">取消</a-button>
        </a-space>
      </a-form-item>
    </a-form>
  </div>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref, nextTick } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { message } from 'ant-design-vue';
import { FileImageOutlined, BoldOutlined, ItalicOutlined, StrikethroughOutlined, OrderedListOutlined, UnorderedListOutlined, CodeOutlined, LinkOutlined, PictureOutlined } from '@ant-design/icons-vue';
import { createArticle, updateArticle, getArticleAdmin, type ArticleRequest } from '@/api/article';
import { getCategories, type CategoryDto } from '@/api/category';
import { getTags, type TagDto } from '@/api/tag';
import TinyEditor from '@/components/TinyEditor.vue';
import { marked } from 'marked';

const route = useRoute(); const router = useRouter();
const loading = ref(false); const isEdit = ref(false);
const categories = ref<CategoryDto[]>([]); const tags = ref<TagDto[]>([]);
const token = ref(localStorage.getItem('accessToken') || '');

const editorMode = ref<'tinymce' | 'markdown'>('tinymce');
const textareaRef = ref<HTMLTextAreaElement | null>(null);
const previewRef = ref<HTMLDivElement | null>(null);
const showPreview = ref(false);
let syncing = false;

const form = reactive<ArticleRequest>({
  title: '', excerpt: '', content: '', cover: '',
  categoryId: '', tagIds: [], isPinned: false, isFeatured: false, isPublished: true, keywords: [],
});

// ===== Markdown 工具栏 =====
marked.setOptions({ breaks: true, gfm: true });
function renderMd(md: string) { return md ? marked.parse(md) as string : ''; }

const mdToolbar = [
  { icon: BoldOutlined, label: '加粗', md: '**文本**' },
  { icon: ItalicOutlined, label: '斜体', md: '*文本*' },
  { icon: StrikethroughOutlined, label: '删除线', md: '~~文本~~' },
  { text: 'H1', label: '一级标题', md: '# ' },
  { text: 'H2', label: '二级标题', md: '## ' },
  { text: 'H3', label: '三级标题', md: '### ' },
  { icon: UnorderedListOutlined, label: '无序列表', md: '- ' },
  { icon: OrderedListOutlined, label: '有序列表', md: '1. ' },
  { icon: CodeOutlined, label: '代码块', md: '```\n\n```' },
  { icon: LinkOutlined, label: '链接', md: '[文本](url)' },
  { icon: PictureOutlined, label: '图片', md: '![图片](url)' },
];

const saved = ref<{ start: number; end: number } | null>(null);
function saveSelection() { const el = textareaRef.value; if (el) saved.value = { start: el.selectionStart, end: el.selectionEnd }; }
function insertMd(md: string) {
  const el = textareaRef.value; if (!el) return;
  if (saved.value) { el.focus(); el.setSelectionRange(saved.value.start, saved.value.end); }
  const start = el.selectionStart, end = el.selectionEnd, sel = form.content.slice(start, end);
  const tpl = sel ? md.replace('文本', sel).replace('图片', sel) : md.replace('文本', '').replace('图片', '');
  const f = sel && !md.includes('文本') && !md.includes('图片') ? md + sel + md : tpl;
  form.content = form.content.slice(0, start) + f + form.content.slice(end);
  const pos = start + f.length; saved.value = null;
  nextTick(() => { el.focus(); el.setSelectionRange(pos, pos); });
}

function syncScroll(s: 'editor' | 'preview') {
  if (syncing || !showPreview.value) return;
  const el = textareaRef.value, pv = previewRef.value; if (!el || !pv) return;
  syncing = true;
  const pct = s === 'editor' ? el.scrollTop / (el.scrollHeight - el.clientHeight) : pv.scrollTop / (pv.scrollHeight - pv.clientHeight);
  if (s === 'editor') pv.scrollTop = pct * (pv.scrollHeight - pv.clientHeight);
  else el.scrollTop = pct * (el.scrollHeight - el.clientHeight);
  setTimeout(() => syncing = false, 10);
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
    // 自动检测：HTML 内容 → TinyMCE，Markdown → Markdown 编辑器
    const isHtml = a.content?.trimStart().startsWith('<');
    editorMode.value = isHtml ? 'tinymce' : 'markdown';
    Object.assign(form, { ...a, cover: a.cover || '', tagIds: a.tagIds || [] });
  }
});
</script>

<template>
  <div>
    <a-form :model="form" layout="vertical">
      <a-form-item label="标题" required><a-input v-model:value="form.title" size="large" placeholder="文章标题" /></a-form-item>
      <a-row :gutter="16">
        <a-col :span="12"><a-form-item label="分类" required><a-select v-model:value="form.categoryId" placeholder="选择分类"><a-select-option v-for="c in categories" :key="c.id" :value="c.id">{{ c.name }}</a-select-option></a-select></a-form-item></a-col>
        <a-col :span="12"><a-form-item label="标签"><a-select v-model:value="form.tagIds" mode="multiple" placeholder="选择标签"><a-select-option v-for="t in tags" :key="t.id" :value="t.id">{{ t.name }}</a-select-option></a-select></a-form-item></a-col>
      </a-row>
      <a-form-item label="摘要"><a-input v-model:value="form.excerpt" placeholder="留空自动提取" /></a-form-item>
      <a-form-item label="封面图片">
        <div style="display:flex;gap:12px">
          <a-upload name="file" action="/api/upload/image" :headers="{ Authorization: `Bearer ${token}` }" :show-upload-list="false" @change="(info:any)=>{ if(info.file.status==='done'){ const u=info.file.response?.data?.url; if(u) form.cover=u } }"><a-button><FileImageOutlined /> 上传</a-button></a-upload>
          <a-input v-model:value="form.cover" placeholder="或输入URL" style="flex:1" />
        </div>
        <img v-if="form.cover" :src="form.cover" style="max-height:120px;border-radius:6px;margin-top:8px" />
      </a-form-item>
      <div style="display:flex;gap:20px;margin-bottom:16px;align-items:center">
        <a-space><span>置顶</span><a-switch v-model:checked="form.isPinned" size="small" /></a-space>
        <a-space><span>精选</span><a-switch v-model:checked="form.isFeatured" size="small" /></a-space>
        <a-space><span>发布</span><a-switch v-model:checked="form.isPublished" size="small" /></a-space>
        <div style="margin-left:auto">
          <a-radio-group v-model:value="editorMode" button-style="solid" size="small">
            <a-radio-button value="tinymce">富文本</a-radio-button>
            <a-radio-button value="markdown">Markdown</a-radio-button>
          </a-radio-group>
        </div>
      </div>

      <!-- TinyMCE 编辑器 -->
      <a-form-item v-show="editorMode === 'tinymce'" label="正文" required><TinyEditor v-model="form.content" placeholder="开始写作..." /></a-form-item>

      <!-- Markdown 编辑器 -->
      <div v-show="editorMode === 'markdown'">
        <div class="md-toolbar">
          <template v-for="btn in mdToolbar" :key="btn.label">
            <a-tooltip :title="btn.label"><a-button size="small" @mousedown="saveSelection" @click="insertMd(btn.md)"><component :is="btn.icon" v-if="btn.icon" /><span v-else>{{ btn.text }}</span></a-button></a-tooltip>
          </template>
          <a-button size="small" style="margin-left:auto" :type="showPreview?'primary':'default'" @click="showPreview=!showPreview">{{ showPreview?'关闭预览':'预览' }}</a-button>
        </div>
        <a-row :gutter="0" class="md-split" style="height:60vh">
          <a-col :span="showPreview?12:24" style="height:100%"><textarea ref="textareaRef" v-model="form.content" class="md-input" style="height:100%" @scroll="()=>syncScroll('editor')" placeholder="使用 Markdown 语法..." /></a-col>
          <a-col v-if="showPreview" :span="12" style="height:100%"><div ref="previewRef" class="md-preview" style="height:100%;overflow-y:auto" @scroll="()=>syncScroll('preview')" v-html="renderMd(form.content)" /></a-col>
        </a-row>
      </div>

      <a-form-item style="margin-top:16px">
        <a-space>
          <a-button type="primary" :loading="loading" @click="handleSubmit">{{ isEdit ? '保存修改' : '发布文章' }}</a-button>
          <a-button @click="router.push('/articles')">取消</a-button>
        </a-space>
      </a-form-item>
    </a-form>
  </div>
</template>

<style scoped>
.md-toolbar { display:flex;align-items:center;gap:2px;padding:6px 8px;background:#fafafa;border:1px solid #d9d9d9;border-bottom:none;border-radius:4px 4px 0 0;flex-wrap:wrap; }
.md-split { border:1px solid #d9d9d9;border-top:none;overflow:hidden; }
.md-input { border:0!important;border-radius:0!important;font-family:monospace;font-size:14px;line-height:1.8;width:100%;outline:none;resize:none;padding:12px; }
.md-preview { padding:16px 20px;line-height:1.8;font-size:15px;color:#333;background:#fff; }
.md-preview :deep(h1) { font-size:1.8em;border-bottom:1px solid #eee;padding-bottom:8px; }
.md-preview :deep(h2) { font-size:1.5em; }
.md-preview :deep(pre) { background:#f5f5f5;padding:16px;border-radius:6px;overflow-x:auto; }
.md-preview :deep(code) { background:#f0f0f0;padding:2px 6px;border-radius:3px;font-size:13px; }
.md-preview :deep(pre code) { background:none;padding:0; }
.md-preview :deep(blockquote) { border-left:3px solid #7c3aed;padding:4px 16px;margin:12px 0;color:#666; }
.md-preview { scrollbar-width:none; }
.md-preview::-webkit-scrollbar { display:none; }
</style>

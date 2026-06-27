<script setup lang="ts">
import { onMounted, onBeforeUnmount, ref, watch } from 'vue';
import { message } from 'ant-design-vue';
import { uploadImageApi } from '@/api/upload';

const props = defineProps<{ modelValue: string; placeholder?: string }>();
const emit = defineEmits<{ (e: 'update:modelValue', v: string): void }>();

const editorId = `tinymce-${Math.random().toString(36).slice(2)}`;
const editorReady = ref(false);

const loadTinymce = () => new Promise<void>((resolve) => {
  if ((window as any).tinymce) return resolve();
  const script = document.createElement('script');
  script.src = 'https://cdnjs.cloudflare.com/ajax/libs/tinymce/6.8.2/tinymce.min.js';
  script.onload = () => resolve();
  document.head.appendChild(script);
});

const initEditor = async () => {
  await loadTinymce();
  const tinymce = (window as any).tinymce;
  if (!tinymce) return;

  tinymce.init({
    selector: `#${editorId}`,
    base_url: 'https://cdnjs.cloudflare.com/ajax/libs/tinymce/6.8.2',
    suffix: '.min',
    menubar: false,
    plugins: 'lists link code image',
    toolbar: 'blocks fontsize | bold italic underline strikethrough | forecolor backcolor | bullist numlist | blockquote link image | removeformat code',
    block_formats: '段落=p;标题1=h1;标题2=h2;标题3=h3;标题4=h4;引用=blockquote;代码=pre',
    height: 300,
    placeholder: props.placeholder || '写点什么...',
    branding: false,
    convert_urls: false, relative_urls: false, remove_script_host: false,

    /** 图片上传 → Minio */
    // 图片上传 → Minio（支持拖拽/粘贴/工具栏按钮）
    images_upload_handler: (blobInfo: any) => new Promise<string>((resolve, reject) => {
      const file = blobInfo.blob();
      uploadImageApi(new File([file], blobInfo.filename(), { type: file.type }))
        .then((res) => resolve(res.url))
        .catch(() => { message.error('图片上传失败'); reject('上传失败'); });
    }),
    // 工具栏图片按钮 → 弹文件选择直接上传
    file_picker_callback: (callback: any, _value: any, meta: any) => {
      if (meta.filetype !== 'image') return;
      const input = document.createElement('input');
      input.type = 'file'; input.accept = 'image/*';
      input.onchange = () => {
        const file = input.files?.[0];
        if (!file) return;
        uploadImageApi(file).then((res) => callback(res.url, { alt: file.name })).catch(() => message.error('上传失败'));
      };
      input.click();
    },

    setup: (editor: any) => {
      editor.on('init', () => {
        editorReady.value = true;
        editor.setContent(props.modelValue || '');
      });
      editor.on('change keyup undo redo', () => {
        emit('update:modelValue', editor.getContent());
      });
    },
  });
};

onMounted(() => initEditor());

watch(() => props.modelValue, (v) => {
  if (!editorReady.value) return;
  const editor = (window as any).tinymce?.get(editorId);
  if (editor && v !== editor.getContent()) editor.setContent(v || '');
});

onBeforeUnmount(() => {
  const inst = (window as any).tinymce?.get(editorId);
  if (inst) inst.remove();
});
</script>

<template>
  <div class="tinymce-wrapper">
    <textarea :id="editorId" style="visibility:hidden"></textarea>
    <div v-if="!editorReady" style="text-align:center;color:#909399;padding:20px">编辑器加载中...</div>
  </div>
</template>

<style scoped>
.tinymce-wrapper { width: 100%; }
:deep(.tox-tinymce) { border-radius: 6px; }
</style>

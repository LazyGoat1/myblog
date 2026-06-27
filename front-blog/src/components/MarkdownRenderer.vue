<script setup lang="ts">
import { computed } from 'vue'
import { Marked } from 'marked'
import { markedHighlight } from 'marked-highlight'
import hljs from 'highlight.js'
import 'highlight.js/styles/github.min.css'

const props = defineProps<{ content: string }>()
const marked = new Marked(markedHighlight({
  langPrefix: 'hljs language-',
  highlight(code: string, lang: string) {
    if (lang && hljs.getLanguage(lang)) return hljs.highlight(code, { language: lang }).value
    return hljs.highlightAuto(code).value
  },
}))
marked.setOptions({ breaks: true, gfm: true })
const html = computed(() => marked.parse(props.content) as string)
</script>

<template>
  <div class="markdown-body" v-html="html" />
</template>

<style>
.markdown-body { font-size: 15px; line-height: 1.85; color: #303133; word-wrap: break-word; }
.markdown-body h1 { font-size: 22px; font-weight: 700; margin: 32px 0 14px; color: #303133; scroll-margin-top: 80px; }
.markdown-body h2 { font-size: 19px; font-weight: 650; margin: 28px 0 12px; color: #303133; padding-bottom: 8px; border-bottom: 1px solid #ebeef5; scroll-margin-top: 80px; }
.markdown-body h3 { font-size: 16px; font-weight: 600; margin: 24px 0 10px; color: #303133; scroll-margin-top: 80px; }
.markdown-body h4 { font-size: 15px; font-weight: 600; margin: 20px 0 8px; color: #606266; scroll-margin-top: 80px; }
.markdown-body p { margin: 0 0 14px; }
.markdown-body pre { margin: 16px 0; padding: 16px 18px; border-radius: 6px; overflow-x: auto; background: #f5f7fa; border: 1px solid #ebeef5; font-size: 13px; line-height: 1.7; }
.markdown-body pre code { background: transparent; padding: 0; font-size: 13px; color: #303133; }
.markdown-body :not(pre) > code { background: #f5f7fa; padding: 2px 6px; border-radius: 4px; font-size: 13px; font-family: ui-monospace, SFMono-Regular, Consolas, monospace; color: #303133; }
.markdown-body blockquote { margin: 16px 0; padding: 12px 18px; border-left: 3px solid #e4e7ed; color: #909399; background: #fafafa; border-radius: 0 6px 6px 0; }
.markdown-body blockquote p { margin: 0; }
.markdown-body ul, .markdown-body ol { padding-left: 22px; margin: 0 0 14px; }
.markdown-body li { margin-bottom: 4px; }
.markdown-body a { color: #303133; text-decoration: underline; text-underline-offset: 3px; text-decoration-color: #c0c4cc; }
.markdown-body a:hover { text-decoration-color: #303133; }
.markdown-body img { max-width: 100%; border-radius: 6px; margin: 16px 0; }
.markdown-body table { width: 100%; border-collapse: collapse; margin: 16px 0; font-size: 14px; }
.markdown-body th, .markdown-body td { padding: 10px 14px; border: 1px solid #ebeef5; text-align: left; }
.markdown-body th { background: #f5f7fa; font-weight: 600; }
.markdown-body hr { border: none; border-top: 1px solid #ebeef5; margin: 28px 0; }
@media (max-width: 640px) {
  .markdown-body { font-size: 14px; }
  .markdown-body h1 { font-size: 19px; }
  .markdown-body h2 { font-size: 17px; }
  .markdown-body pre { padding: 12px; font-size: 11px; }
  .markdown-body table { display: block; overflow-x: auto; }
}
</style>

<style scoped>.md :deep(a) { color: var(--accent) !important; } .md :deep(h2) { border-left: 3px solid var(--accent); padding-left: 12px; }</style>

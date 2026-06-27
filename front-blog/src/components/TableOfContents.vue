<script setup lang="ts">
import { ref, onMounted, onUnmounted, nextTick } from 'vue'

interface Heading { id: string; text: string; level: number; children: Heading[] }

const tree = ref<Heading[]>([])
const activeId = ref('')
const collapsed = ref<Set<string>>(new Set())  // 折叠的节点 ID 集合

/** 从文章提取 h1-h4 标题，构建树形层级 */
function extractHeadings() {
  nextTick(() => {
    const el = document.querySelector('.article-body')
    if (!el) return
    const nodes = el.querySelectorAll('h1, h2, h3, h4')
    const flat: { id: string; text: string; level: number }[] = []
    nodes.forEach((node, idx) => {
      const text = node.textContent?.trim() || ''
      if (!text) return
      const id = node.id || `hd-${idx}`
      node.id = id
      flat.push({ id, text, level: parseInt(node.tagName.charAt(1)) })
    })
    tree.value = buildTree(flat)
    // 默认展开所有
    collapsed.value = new Set()
    if (flat.length && !activeId.value) activeId.value = flat[0].id
    handleScroll()
  })
}

/** 扁平列表构建树 */
function buildTree(flat: { id: string; text: string; level: number }[]): Heading[] {
  const root: Heading[] = []
  const stack: Heading[] = []
  for (const item of flat) {
    const node: Heading = { ...item, children: [] }
    while (stack.length && stack[stack.length - 1].level >= node.level) stack.pop()
    if (stack.length) stack[stack.length - 1].children.push(node)
    else root.push(node)
    stack.push(node)
  }
  return root
}

function toggleCollapse(id: string) {
  if (collapsed.value.has(id)) collapsed.value.delete(id)
  else collapsed.value.add(id)
  collapsed.value = new Set(collapsed.value)  // trigger reactivity
}

/** 递归渲染树节点 */
function renderNodes(nodes: Heading[], depth: number = 0) {
  return nodes.flatMap(h => {
    const items: any[] = [{ ...h, depth, hasChildren: h.children.length > 0, collapsed: collapsed.value.has(h.id) }]
    if (!collapsed.value.has(h.id)) items.push(...renderNodes(h.children, depth + 1))
    return items
  })
}

function handleScroll() {
  const all = renderNodes(tree.value)
  for (let i = all.length - 1; i >= 0; i--) {
    const el = document.getElementById(all[i].id)
    if (el && el.getBoundingClientRect().top <= 100) { activeId.value = all[i].id; return }
  }
}

function scrollTo(id: string) {
  const el = document.getElementById(id)
  if (el) el.scrollIntoView({ behavior: 'smooth', block: 'start' })
}

onMounted(() => {
  extractHeadings()
  window.addEventListener('scroll', handleScroll, { passive: true })
})
onUnmounted(() => window.removeEventListener('scroll', handleScroll))
defineExpose({ extractHeadings })
</script>

<template>
  <nav v-if="tree.length" class="toc-card">
    <h4 class="toc-title">目录</h4>
    <ul class="toc-list">
      <template v-for="h in renderNodes(tree)" :key="h.id">
        <li
          :class="['toc-item', { active: activeId === h.id }]"
          :style="{ paddingLeft: `${h.depth * 14 + 8}px` }"
          @click="h.hasChildren ? toggleCollapse(h.id) : scrollTo(h.id)"
        >
          <span v-if="h.hasChildren" class="toc-toggle">{{ h.collapsed ? '▸' : '▾' }}</span>
          <span class="toc-text" @click.stop="scrollTo(h.id)">{{ h.text }}</span>
        </li>
      </template>
    </ul>
  </nav>
</template>

<style scoped>
.toc-card {
  background: var(--blog-card); border-radius: 8px;
  box-shadow: 0 2px 12px rgba(0,0,0,0.04); border: 1px solid var(--blog-border-light);
  padding: 16px; margin-top: 32px; margin-bottom: 16px;
  /* sticky 在父级 .article-sidebar 上 */
}
.toc-title { font-size: 14px; font-weight: 700; margin: 0 0 10px; color: var(--blog-text); }
.toc-list { list-style: none; margin: 0; padding: 0; max-height: 60vh; overflow-y: auto; }
.toc-item {
  display: flex; align-items: baseline; gap: 4px;
  font-size: 13px; color: var(--blog-text2); cursor: pointer;
  padding: 4px 8px; border-radius: 4px;
  border-left: 2px solid transparent;
  transition: color .15s, background .15s, border-color .15s;
  line-height: 1.6;
}
.toc-item:hover { color: var(--blog-text); background: var(--blog-hover); }
.toc-item.active { color: var(--blog-text); font-weight: 600; border-left-color: var(--blog-text); background: var(--blog-hover); }
.toc-toggle { font-size: 10px; flex-shrink: 0; width: 14px; text-align: center; }
.toc-text { overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
</style>

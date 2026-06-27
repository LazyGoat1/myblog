<script setup lang="ts">
/** 多标签页栏 */
import { watch, ref, reactive } from 'vue';
import { useRoute, useRouter } from 'vue-router';

interface Tab { path: string; title: string; }

const route = useRoute();
const router = useRouter();
const tabs = ref<Tab[]>([]);
const homeTab: Tab = { path: '/dashboard', title: '仪表盘' };
const contextMenu = reactive({ visible: false, x: 0, y: 0, tab: null as Tab | null });
let updating = false; // 防止递归

// 添加标签 + 清理离开的临时页
watch(() => route.path, (newPath, oldPath) => {
  if (updating) return;
  // 离开编辑/创建页面时，自动关闭旧标签
  if (oldPath && oldPath.includes('/change-password')) {
    const idx = tabs.value.findIndex(t => t.path === oldPath);
    if (idx !== -1) tabs.value.splice(idx, 1);
  }
  const title = (route.meta?.title as string) || newPath;
  const exist = tabs.value.find(t => t.path === newPath);
  if (!exist) tabs.value.push({ path: newPath, title });
  // 确保首页始终在最前
  ensureHome();
}, { immediate: true });

function switchTab(tab: Tab) { router.push(tab.path); }
function closeTab(e: Event, tab: Tab) { e.stopPropagation(); doRemove(tab); }

/** 安全移除 + 自动跳转 */
function doRemove(tab: Tab) {
  if (tab.path === homeTab.path) return;
  const idx = tabs.value.findIndex(t => t.path === tab.path);
  if (idx === -1) return;
  updating = true;
  tabs.value.splice(idx, 1);
  if (route.path === tab.path) {
    router.push(tabs.value[Math.min(idx, tabs.value.length - 1)]?.path || homeTab.path);
  }
  updating = false;
}

/** 确保首页标签存在且在最前（不触发递归） */
function ensureHome() {
  const has = tabs.value.findIndex(t => t.path === homeTab.path);
  if (has > 0) {
    const [h] = tabs.value.splice(has, 1);
    tabs.value.unshift(h);
  } else if (has === -1) {
    tabs.value.unshift(homeTab);
  }
}

// 右键菜单
function onContextMenu(e: MouseEvent, tab: Tab) {
  e.preventDefault();
  contextMenu.x = e.clientX; contextMenu.y = e.clientY;
  contextMenu.tab = tab; contextMenu.visible = true;
}
function hideMenu() { contextMenu.visible = false; }

/** 关闭当前（右键选中的那个标签） */
function closeCurrent() {
  const tab = contextMenu.tab;
  hideMenu();
  if (tab && tab.path !== homeTab.path) doRemove(tab);
}

/** 关闭其他：只保留首页 + 当前标签 */
function closeOthers() {
  const cur = contextMenu.tab;
  hideMenu();
  if (!cur) return;
  updating = true;
  tabs.value = tabs.value.filter(t => t.path === homeTab.path || t.path === cur.path);
  router.push(cur.path);
  ensureHome();
  updating = false;
}

/** 关闭全部：只保留首页 */
function closeAll() {
  hideMenu();
  updating = true;
  tabs.value = [homeTab];
  router.push(homeTab.path);
  updating = false;
}
</script>

<template>
  <div class="tab-bar">
    <div
      v-for="tab in tabs" :key="tab.path"
      :class="['tab-item', { active: route.path === tab.path }]"
      @click="switchTab(tab)"
      @contextmenu="(e: MouseEvent) => onContextMenu(e, tab)"
    >
      <span class="tab-title">{{ tab.title }}</span>
      <span v-if="tab.path !== '/dashboard'" class="tab-close" @click="(e: Event) => closeTab(e, tab)">×</span>
    </div>

    <Teleport to="body">
      <div v-if="contextMenu.visible" class="ctx-overlay" @click="hideMenu" />
      <div v-if="contextMenu.visible" class="ctx-menu" :style="{ left: contextMenu.x + 'px', top: contextMenu.y + 'px' }">
        <div class="ctx-item" @click="closeCurrent">关闭当前</div>
        <div class="ctx-item" @click="closeOthers">关闭其他</div>
        <div class="ctx-divider" />
        <div class="ctx-item ctx-danger" @click="closeAll">关闭全部</div>
      </div>
    </Teleport>
  </div>
</template>

<style scoped>
.tab-bar { display: flex; align-items: center; gap: 4px; height: 36px; padding: 0 12px; background: #fff; border-bottom: 1px solid #f0f0f0; overflow-x: auto; white-space: nowrap; }
.tab-item { display: flex; align-items: center; gap: 6px; padding: 4px 14px; font-size: 13px; color: #666; border-radius: 4px; cursor: pointer; transition: all .15s; background: #fafafa; border: 1px solid transparent; max-width: 160px; user-select: none; }
.tab-item:hover { color: #7c3aed; background: #f5f3ff; }
.tab-item.active { color: #7c3aed; background: #fff; font-weight: 500; border-color: #e8e0ff; }
.tab-title { overflow: hidden; text-overflow: ellipsis; }
.tab-close { font-size: 15px; line-height: 1; padding: 0 2px; border-radius: 2px; flex-shrink: 0; }
.tab-close:hover { color: #ef4444; background: #fee2e2; }
.tab-bar::-webkit-scrollbar { height: 2px; }
.tab-bar::-webkit-scrollbar-thumb { background: #ddd; border-radius: 1px; }
</style>

<style>
.ctx-overlay { position: fixed; inset: 0; z-index: 999; }
.ctx-menu { position: fixed; z-index: 1000; background: #fff; border-radius: 8px; box-shadow: 0 6px 16px rgba(0,0,0,0.12); padding: 4px; min-width: 140px; }
.ctx-item { padding: 8px 16px; font-size: 13px; color: #333; cursor: pointer; border-radius: 4px; transition: background .15s; }
.ctx-item:hover { background: #f5f5f5; }
.ctx-divider { height: 1px; background: #f0f0f0; margin: 4px 0; }
.ctx-danger { color: #ef4444; }
.ctx-danger:hover { background: #fee2e2; }
</style>

<script setup lang="ts">
import { ref, computed } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import SiderMenu from './components/SiderMenu.vue';
import HeaderBar from './components/HeaderBar.vue';
import TabBar from './components/TabBar.vue';
import FooterBar from './components/FooterBar.vue';
import { MENU_GROUPS } from './components/menuData';

const route = useRoute(); const router = useRouter();
const collapsed = ref(false); const openKeys = ref<string[]>(['content']);

const selectedKeys = computed(() => { const p = route.path; if (p.startsWith('/articles')) return ['/articles']; return [p]; });
const breadcrumbs = computed(() => { const r: { name: string; path?: string }[] = []; const seg = route.path.split('/')[1]; const g = MENU_GROUPS[seg]; if (g) r.push({ name: g }); for (const m of route.matched) { const t = m.meta?.title as string; if (t) r.push({ name: t, path: m.path }); } return r; });
function onMenuClick(key: string) { router.push(key); if (key === '/dashboard') openKeys.value = []; }
function onOpenChange(keys: string[]) { const latest = keys.find(k => !openKeys.value.includes(k)); openKeys.value = latest ? [latest] : keys; }
</script>

<template>
  <a-layout class="root-layout">
    <SiderMenu :collapsed="collapsed" :open-keys="openKeys" :selected-keys="selectedKeys"
      @open-change="onOpenChange" @menu-click="onMenuClick" />
    <a-layout>
      <HeaderBar :breadcrumbs="breadcrumbs" :collapsed="collapsed" @toggle="collapsed = !collapsed" />
      <TabBar />
      <a-layout-content class="scroll-content">
        <div class="content-card"><router-view /></div>
      </a-layout-content>
      <FooterBar />
    </a-layout>
  </a-layout>
</template>

<style scoped>
/* 固定侧边栏 + 固定顶栏 + 内容滚动 */
.root-layout { height: 100vh; overflow: hidden; }
.scroll-content { overflow-y: auto; padding: 16px 24px; background: #f0f2f5; }
.content-card { background: #fff; padding: 24px; border-radius: 8px; }
:deep(.ant-layout-header) { position: sticky; top: 0; z-index: 9; flex-shrink: 0; }
:deep(.ant-layout .tab-bar) { position: sticky; top: 56px; z-index: 8; flex-shrink: 0; height: 36px; }
</style>

<script setup lang="ts">
import { menuItems } from './menuData';
const props = defineProps<{ collapsed: boolean; openKeys: string[]; selectedKeys: string[] }>();
const emit = defineEmits<{ openChange: [keys: string[]]; menuClick: [key: string] }>();
</script>

<template>
  <a-layout-sider :collapsed="collapsed" :width="220" :collapsed-width="64" :trigger="null" collapsible theme="dark">
    <div class="logo-box">
      <span class="logo-icon">B</span>
      <transition name="fade"><span v-show="!collapsed" class="logo-text">博客管理</span></transition>
    </div>
    <a-menu theme="dark" mode="inline" :selected-keys="selectedKeys" :open-keys="openKeys" :inline-collapsed="collapsed"
      @click="(info: { key: string }) => emit('menuClick', info.key)" @openChange="(keys: string[]) => emit('openChange', keys)">
      <a-menu-item v-for="item in menuItems.filter(m => !('children' in m))" :key="item.key">
        <template #icon><component :is="item.icon" /></template><span>{{ item.label }}</span>
      </a-menu-item>
      <a-sub-menu v-for="item in menuItems.filter(m => 'children' in m)" :key="item.key">
        <template #icon><component :is="item.icon" /></template><template #title>{{ item.label }}</template>
        <a-menu-item v-for="c in item.children" :key="c.key">{{ c.label }}</a-menu-item>
      </a-sub-menu>
    </a-menu>
  </a-layout-sider>
</template>

<style scoped>
.logo-box { height:56px;display:flex;align-items:center;justify-content:center;gap:10px;border-bottom:1px solid rgba(255,255,255,.06); }
.logo-icon { width:32px;height:32px;background:linear-gradient(135deg,#7c3aed,#a78bfa);border-radius:6px;display:flex;align-items:center;justify-content:center;color:#fff;font-weight:bold;font-size:16px;flex-shrink:0; }
.logo-text { color:#fff;font-size:16px;font-weight:600;white-space:nowrap; }
.fade-enter-active,.fade-leave-active { transition:opacity .2s; }
.fade-enter-from,.fade-leave-to { opacity:0; }
</style>

<script setup lang="ts">
import { ref, watch, onMounted } from 'vue'
import { NConfigProvider, NMessageProvider, darkTheme, zhCN, dateZhCN } from 'naive-ui'
import BlogLayout from './layouts/BlogLayout.vue'

type ThemeMode = 'light' | 'dark' | 'system'
const KEY = 'blog-theme-mode'
const mode = ref<ThemeMode>((localStorage.getItem(KEY) as ThemeMode) || 'system')
const systemDark = ref(false)

function applyMode(m: ThemeMode) {
  mode.value = m
  localStorage.setItem(KEY, m)
}

const isDark = ref(false)
function updateDark() {
  if (mode.value === 'dark') isDark.value = true
  else if (mode.value === 'light') isDark.value = false
  else isDark.value = systemDark.value
  document.documentElement.classList.toggle('dark', isDark.value)
}

const mql = window.matchMedia('(prefers-color-scheme: dark)')
systemDark.value = mql.matches
mql.addEventListener('change', (e) => { systemDark.value = e.matches; updateDark() })

watch(mode, updateDark, { immediate: true })
onMounted(() => updateDark())
</script>

<template>
  <NConfigProvider :theme="isDark ? darkTheme : undefined" :locale="zhCN" :date-locale="dateZhCN">
    <NMessageProvider>
      <BlogLayout :dark="isDark" :theme-mode="mode" @update:theme-mode="(m:string) => applyMode(m as ThemeMode)" />
    </NMessageProvider>
  </NConfigProvider>
</template>

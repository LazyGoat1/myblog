<script setup lang="ts">
import { ref, onMounted, onUnmounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import AppHeader from '../components/AppHeader.vue'
import HeroBanner from '../components/HeroBanner.vue'
import AppFooter from '../components/AppFooter.vue'

const props = defineProps<{ dark: boolean; themeMode: string }>()
const emit = defineEmits<{ (e: 'update:themeMode', m: string): void }>()

const route = useRoute()
const showBackTop = ref(false)
function onScroll() { showBackTop.value = window.scrollY > 400 }
function toTop() { window.scrollTo({ top: 0, behavior: 'smooth' }) }
onMounted(() => window.addEventListener('scroll', onScroll, { passive: true }))
onUnmounted(() => window.removeEventListener('scroll', onScroll))
// 每次路由变化上报访问记录
watch(() => route.path, (path) => {
  const base = window.location.origin
  fetch(`${base}/api/admin/analytics/visit`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ path }),
  }).catch(() => {})
}, { immediate: true })

/* Theme color picker */
const showSettings = ref(false)
const colorKey = ref(localStorage.getItem('blog-accent') || 'purple')

type Preset = { name: string; accent: string; light: string; dark: string; rgb: string; lightRgb: string; darkRgb: string; bgLight: string }
const presets: Record<string, Preset> = {
  purple: { name: '紫色', accent: '#7c3aed', light: '#a78bfa', dark: '#6d28d9', rgb: '124,58,237', lightRgb: '167,139,250', darkRgb: '109,40,217', bgLight: '#f5f3ff' },
  blue:   { name: '蓝色', accent: '#3b82f6', light: '#60a5fa', dark: '#2563eb', rgb: '59,130,246', lightRgb: '96,165,250', darkRgb: '37,99,235', bgLight: '#eff6ff' },
  green:  { name: '绿色', accent: '#10b981', light: '#34d399', dark: '#059669', rgb: '16,185,129', lightRgb: '52,211,153', darkRgb: '5,150,105', bgLight: '#ecfdf5' },
  orange: { name: '橙色', accent: '#f97316', light: '#fb923c', dark: '#ea580c', rgb: '249,115,22', lightRgb: '251,146,60', darkRgb: '234,88,12', bgLight: '#fff7ed' },
  pink:   { name: '粉色', accent: '#ec4899', light: '#f472b6', dark: '#db2777', rgb: '236,72,153', lightRgb: '244,114,182', darkRgb: '219,39,119', bgLight: '#fdf2f8' },
  teal:   { name: '青色', accent: '#14b8a6', light: '#2dd4bf', dark: '#0d9488', rgb: '20,184,166', lightRgb: '45,212,191', darkRgb: '13,148,136', bgLight: '#f0fdfa' },
}

function applyColorCustom(accent: string, light: string, dark: string) {
  const r = document.documentElement
  r.style.setProperty('--accent', accent)
  r.style.setProperty('--accent-light', light || accent)
  r.style.setProperty('--accent-dark', dark || accent)
}
function applyColor(key: string) {
  const p = presets[key]; if (!p) return
  colorKey.value = key; localStorage.setItem('blog-accent', key)
  const r = document.documentElement
  r.style.setProperty('--accent', p.accent)
  r.style.setProperty('--accent-light', p.light)
  r.style.setProperty('--accent-dark', p.dark)
  r.style.setProperty('--accent-rgb', p.rgb)
  r.style.setProperty('--accent-light-rgb', p.lightRgb)
  r.style.setProperty('--accent-dark-rgb', p.darkRgb)
  r.style.setProperty('--accent-bg-light', p.bgLight)
}
onMounted(async () => {
  // 优先从站点配置读取主题色
  try {
    const res = await fetch('/api/site/config/config')
    const json = await res.json()
    const kv = json?.data || json || {}
    if (kv.theme_primary) applyColorCustom(kv.theme_primary, kv.theme_primary_light, kv.theme_primary_dark)
    else applyColor(colorKey.value)
  } catch { applyColor(colorKey.value) }
})
</script>

<template>
  <div class="blog-layout">
    <AppHeader :dark="dark" :theme-mode="themeMode" @update:theme-mode="emit('update:themeMode', $event)" />
    <HeroBanner />
    <main class="blog-main">
      <div class="main-inner"><div class="main-content"><router-view /></div></div>
    </main>
    <AppFooter />

    <!-- Settings gear: right center -->
    <button :class="['float-btn', 'settings-gear', { active: showSettings }]" title="主题色" @click="showSettings = !showSettings">
      <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 0 1 0 2.83 2 2 0 0 1-2.83 0l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 0 1-2 2 2 2 0 0 1-2-2v-.09A1.65 1.65 0 0 0 9 19.4a1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 0 1-2.83 0 2 2 0 0 1 0-2.83l.06-.06A1.65 1.65 0 0 0 4.68 15a1.65 1.65 0 0 0-1.51-1H3a2 2 0 0 1-2-2 2 2 0 0 1 2-2h.09A1.65 1.65 0 0 0 4.6 9a1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 0 1 0-2.83 2 2 0 0 1 2.83 0l.06.06A1.65 1.65 0 0 0 9 4.68a1.65 1.65 0 0 0 1-1.51V3a2 2 0 0 1 2-2 2 2 0 0 1 2 2v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 0 1 2.83 0 2 2 0 0 1 0 2.83l-.06.06A1.65 1.65 0 0 0 19.4 9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 0 1 2 2 2 2 0 0 1-2 2h-.09a1.65 1.65 0 0 0-1.51 1z"/></svg>
    </button>

    <!-- Back to top: bottom right -->
    <button v-show="showBackTop" class="float-btn back-top-btn" @click="toTop" title="回到顶部">
      <svg viewBox="0 0 24 24" width="17" height="17" fill="none" stroke="currentColor" stroke-width="2.5"><polyline points="18 15 12 9 6 15"/></svg>
    </button>

    <!-- Color picker -->
    <div v-if="showSettings" class="settings-overlay" @click="showSettings = false">
      <div class="settings-card" @click.stop>
        <h4>主题色</h4>
        <div class="color-grid">
          <button v-for="(p, key) in presets" :key="key" :class="['color-swatch', { active: colorKey === key }]" :style="{ background: p.accent }" :title="p.name" @click="applyColor(key)">
            <svg v-if="colorKey === key" width="13" height="13" viewBox="0 0 24 24" fill="none" stroke="#fff" stroke-width="3"><polyline points="20 6 9 17 4 12"/></svg>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.blog-layout { min-height: 100vh; display: flex; flex-direction: column; }
.blog-main { flex: 1; width: 100%; background: var(--blog-bg); }
.main-inner { max-width: 1200px; margin: 0 auto; padding: 32px 28px; }
.main-content { min-width: 0; }

/* Settings gear: right center */
.settings-gear {
  position: fixed; right: 28px; top: 50%; transform: translateY(-50%);
  z-index: 200;
  width: 42px; height: 42px; border-radius: 50%;
  border: 1px solid var(--blog-border); background: var(--blog-card);
  color: var(--blog-text2); box-shadow: 0 2px 12px rgba(0,0,0,0.08);
  cursor: pointer; display: flex; align-items: center; justify-content: center;
  transition: color .2s, box-shadow .2s, border-color .2s;
}
.settings-gear:hover { color: var(--blog-text); border-color: var(--blog-text3); box-shadow: 0 4px 16px rgba(0,0,0,0.12); }
.settings-gear.active { color: #303133; }

/* Back to top: bottom right */
.back-top-btn {
  position: fixed; right: 28px; bottom: 36px; z-index: 99;
  width: 42px; height: 42px; border-radius: 50%;
  border: 1px solid var(--blog-border); background: var(--blog-card);
  color: var(--blog-text2); box-shadow: 0 2px 12px rgba(0,0,0,0.08);
  cursor: pointer; display: flex; align-items: center; justify-content: center;
  transition: color .2s, box-shadow .2s, border-color .2s;
}
.back-top-btn:hover { color: var(--blog-text); border-color: var(--blog-text3); box-shadow: 0 4px 16px rgba(0,0,0,0.12); }

/* Settings popover */
.settings-overlay { position: fixed; inset: 0; z-index: 300; }
.settings-card {
  position: fixed; top: 50%; right: 88px; transform: translateY(-50%);
  background: var(--blog-card); border-radius: 12px; padding: 16px 18px;
  box-shadow: 0 8px 32px rgba(0,0,0,0.12); min-width: 180px;
  border: 1px solid var(--blog-border-light);
}
.settings-card h4 { margin: 0 0 12px; font-size: 13px; color: var(--blog-text3); font-weight: 500; }
.color-grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 8px; }
.color-swatch {
  width: 36px; height: 36px; border-radius: 10px; border: 2px solid transparent;
  cursor: pointer; display: flex; align-items: center; justify-content: center;
  transition: transform .15s, border-color .15s;
}
.color-swatch:hover { transform: scale(1.1); }
.color-swatch.active { border-color: #333; }
html.dark .color-swatch.active { border-color: #e5e5e5; }

@media (max-width: 960px) {
  .main-inner { padding: 16px 12px; }
}
@media (max-width: 640px) {
  .main-inner { padding: 8px 8px; }
  .settings-gear { display: none; }
  .back-top-btn { right: 10px; bottom: 14px; width: 34px; height: 34px; }
  .settings-card { right: 12px; left: 12px; top: auto; bottom: 60px; transform: none; min-width: auto; }
}
</style>

<style>.page-fade-enter-active,.page-fade-leave-active{transition:opacity .15s ease}.page-fade-enter-from,.page-fade-leave-to{opacity:0}</style>

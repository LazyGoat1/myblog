<script setup lang="ts">
import { computed, inject, onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import type { Ref } from 'vue'
import bgcImg from '../assets/images/bgc.webp'

const route = useRoute()
const isHome = computed(() => route.name === 'Home')
const routeTitle = computed(() => (route.meta as any)?.title as string || '')

// 站点配置
const cfg = ref<Record<string, string>>({})
onMounted(async () => {
  try {
    const res = await fetch('/api/site/config/config')
    const json = await res.json()
    cfg.value = json?.data || json || {}
  } catch { /* default */ }
})

const heroBg = computed(() => cfg.value.hero_background || bgcImg)
const heroTitle = computed(() => cfg.value.hero_title || '')
const heroSubtitle = computed(() => cfg.value.hero_subtitle || cfg.value.site_description || '')

// Article detail page provides these
const injectedTitle = inject<Ref<string>>('heroTitle', undefined as any)
const injectedMeta = inject<Ref<string>>('heroMeta', undefined as any)
</script>

<template>
  <div class="hero-banner" :style="{ backgroundImage: `url(${heroBg})` }">
    <div class="hero-overlay" />
    <div class="hero-fade" />
    <div class="hero-content">
      <template v-if="isHome">
        <h1 class="hero-title">{{ heroTitle }}</h1>
        <p class="hero-desc">{{ heroSubtitle }}</p>
      </template>
      <template v-else-if="injectedTitle">
        <h1 class="hero-title">{{ (injectedTitle as any)?.value || routeTitle }}</h1>
        <p class="hero-desc" v-if="injectedMeta">{{ (injectedMeta as any)?.value || '' }}</p>
      </template>
      <template v-else>
        <h1 class="hero-title">{{ routeTitle }}</h1>
      </template>
    </div>
  </div>
</template>

<style scoped>
.hero-banner { position: relative; width: 100%; height: 280px; background-size: cover; background-position: center; overflow: hidden; }
.hero-overlay { position: absolute; inset: 0; background: rgba(0,0,0,0.35); }
.hero-fade { position: absolute; bottom: 0; left: 0; right: 0; height: 60%; background: linear-gradient(transparent, var(--blog-bg)); }
.hero-content { position: relative; z-index: 2; max-width: 1200px; margin: 0 auto; padding: 80px 24px 0; text-align: center; color: #fff; }
.hero-title { font-size: 36px; font-weight: 700; margin: 0 0 12px; text-shadow: 0 2px 8px rgba(0,0,0,0.3); }
.hero-desc { font-size: 16px; opacity: 0.9; margin: 0; text-shadow: 0 1px 4px rgba(0,0,0,0.3); max-width: 600px; margin: 0 auto; }
@media (max-width: 640px) {
  .hero-banner { height: 200px; }
  .hero-content { padding: 50px 16px 0; }
  .hero-title { font-size: 24px; margin-bottom: 6px; }
  .hero-desc { font-size: 13px; max-width: 100%; }
}
</style>

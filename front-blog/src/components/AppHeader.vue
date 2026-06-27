<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'

const props = defineProps<{ dark: boolean; themeMode: string }>()
const emit = defineEmits<{ (e: 'update:themeMode', m: string): void }>()
const router = useRouter()

const scrolled = ref(false)
const siteName = ref('MyBlog')

// 默认导航（后端配置不可用时兜底）
const defaultNav = [
  { label: '博客', path: '/', icon: 'icon-boke' },
  { label: '归档', path: '/archive', icon: 'icon-guidang' },
  { label: '分类', path: '/categories', icon: 'icon-folder' },
  { label: '标签', path: '/tags', icon: 'icon-biaoqian' },
  { label: '友链', path: '/links', icon: 'icon-lianjie' },
  { label: '碎碎念', path: '/message', icon: 'icon-liuyan' },
  { label: '关于', path: '/about', icon: 'icon-guanyu' },
  { label: '塔罗', path: '/tarot', icon: '🔮' },
]
const navItems = ref(defaultNav)

function onScroll() { scrolled.value = window.scrollY > 60 }
onMounted(async () => {
  window.addEventListener('scroll', onScroll, { passive: true })
  try {
    const res = await fetch('/api/site/config/config')
    const json = await res.json()
    const kv = json?.data || json || {}
    if (kv.site_name) siteName.value = kv.site_name
    // 动态导航菜单
    if (kv.nav_items) {
      try { const parsed = JSON.parse(kv.nav_items); if (Array.isArray(parsed) && parsed.length) navItems.value = parsed }
      catch { /* JSON 解析失败用默认 */ }
    }
  } catch { /* default */ }
})
onUnmounted(() => window.removeEventListener('scroll', onScroll))

const searchVisible = ref(false); const keyword = ref(''); const mobileNav = ref(false); const si = ref<HTMLInputElement | null>(null)
function openSearch() { searchVisible.value = true; keyword.value = ''; setTimeout(() => si.value?.focus(), 100) }
function doSearch() {
  const kw = keyword.value.trim()
  if (!kw) return
  searchVisible.value = false; keyword.value = ''
  router.push({ name: 'Search', query: { q: kw } })
}
</script>

<template>
  <header class="site-header" :class="{ scrolled, dark }">
    <div class="header-inner">
      <div class="header-left">
        <router-link to="/" class="site-title">{{ siteName }}</router-link>
        <nav class="nav-desktop">
          <router-link v-for="item in navItems" :key="item.path" :to="item.path" class="nav-link"><i v-if="item.icon.startsWith('icon-')" :class="['iconfont', item.icon]" /><span v-else class="nav-emoji">{{ item.icon }}</span> {{ item.label }}</router-link>
        </nav>
      </div>

      <div class="header-right">
        <!-- Search icon -->
        <button class="icon-btn" @click="openSearch">
          <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
        </button>

        <!-- Theme pill toggle -->
        <div class="theme-pill">
          <button :class="['pill-opt', { active: themeMode === 'light' }]" title="浅色" @click="emit('update:themeMode', 'light')">
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="12" cy="12" r="5"/><line x1="12" y1="1" x2="12" y2="3"/><line x1="12" y1="21" x2="12" y2="23"/><line x1="4.22" y1="4.22" x2="5.64" y2="5.64"/><line x1="18.36" y1="18.36" x2="19.78" y2="19.78"/><line x1="1" y1="12" x2="3" y2="12"/><line x1="21" y1="12" x2="23" y2="12"/><line x1="4.22" y1="19.78" x2="5.64" y2="18.36"/><line x1="18.36" y1="5.64" x2="19.78" y2="4.22"/></svg>
          </button>
          <button :class="['pill-opt', { active: themeMode === 'dark' }]" title="深色" @click="emit('update:themeMode', 'dark')">
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M21 12.79A9 9 0 1111.21 3 7 7 0 0021 12.79z"/></svg>
          </button>
          <button :class="['pill-opt', { active: themeMode === 'system' }]" title="跟随系统" @click="emit('update:themeMode', 'system')">
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><rect x="2" y="3" width="20" height="14" rx="2"/><line x1="8" y1="21" x2="16" y2="21"/><line x1="12" y1="17" x2="12" y2="21"/></svg>
          </button>
        </div>

        <button class="mobile-btn" @click="mobileNav = !mobileNav">
          {{ mobileNav ? '✕' : '☰' }}
        </button>
      </div>
    </div>

    <nav v-if="mobileNav" class="nav-mobile">
      <router-link v-for="item in navItems" :key="item.path" :to="item.path" class="mobile-link" @click="mobileNav = false"><i v-if="item.icon.startsWith('icon-')" :class="['iconfont', item.icon]" /><span v-else class="nav-emoji">{{ item.icon }}</span> {{ item.label }}</router-link>
    </nav>

    <!-- Search modal -->
    <Teleport to="body">
      <transition name="search-fade">
        <div v-if="searchVisible" class="search-overlay" @click="searchVisible = false">
          <div class="search-modal" @click.stop>
            <input ref="si" v-model="keyword" type="text" placeholder="搜索文章..." class="search-modal-input" @keyup.enter="doSearch" @keyup.esc="searchVisible = false" />
            <button class="search-modal-btn" @click="doSearch">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round"><circle cx="11" cy="11" r="8"/><line x1="21" y1="21" x2="16.65" y2="16.65"/></svg>
            </button>
          </div>
        </div>
      </transition>
    </Teleport>
  </header>
</template>

<style scoped>
.site-header {
  position: fixed; top: 0; left: 0; right: 0; z-index: 100;
  background: transparent; border-bottom: none;
  transition: background .3s, box-shadow .3s;
}
.site-header.scrolled {
  background: rgba(255,255,255,0.95); backdrop-filter: blur(8px);
  box-shadow: 0 1px 8px rgba(0,0,0,0.06);
}
.site-header.dark.scrolled { background: rgba(35,35,35,0.95); box-shadow: 0 1px 8px rgba(0,0,0,0.3); }

.header-inner {
  max-width: 1200px; margin: 0 auto; padding: 0 28px;
  height: 58px; display: flex; align-items: center; justify-content: space-between;
}
.header-left { display: flex; align-items: center; gap: 28px; }

.site-title {
  font-family: var(--blog-serif); font-size: 18px; font-weight: 800;
  color: #fff; text-decoration: none; letter-spacing: 0.5px; white-space: nowrap;
  text-shadow: 0 1px 4px rgba(0,0,0,0.3); transition: color .3s, text-shadow .3s;
}
.scrolled .site-title { color: #303133; text-shadow: none; }
.dark.scrolled .site-title { color: #e5e5e5; }

.nav-desktop { display: flex; align-items: center; gap: 2px; }
.nav-link {
  font-size: 13px; color: rgba(255,255,255,0.9); text-decoration: none;
  padding: 6px 10px; border-radius: 4px; white-space: nowrap;
  display: inline-flex; align-items: center; gap: 4px;
  text-shadow: 0 1px 3px rgba(0,0,0,0.2); transition: color .2s, background .2s, text-shadow .3s;
}
.nav-link .iconfont { font-size: 14px; }
.nav-link:hover { color: #fff; background: rgba(255,255,255,0.15); }
.nav-link.router-link-active { color: #fff; background: rgba(255,255,255,0.12); }
.scrolled .nav-link { color: #606266; text-shadow: none; }
.scrolled .nav-link:hover { color: #303133; background: #f5f7fa; }
.scrolled .nav-link.router-link-active { color: #303133; font-weight: 600; }
.dark.scrolled .nav-link { color: #b0b0b0; }
.dark.scrolled .nav-link:hover { color: #e5e5e5; background: #333; }
.dark.scrolled .nav-link.router-link-active { color: #e5e5e5; }

.header-right { display: flex; align-items: center; gap: 12px; }

.icon-btn {
  background: none; border: none; cursor: pointer; padding: 6px;
  color: rgba(255,255,255,0.9); display: flex; align-items: center; font-size: 17px;
  transition: color .2s;
}
.icon-btn:hover { color: #fff; }
.scrolled .icon-btn { color: #606266; }
.scrolled .icon-btn:hover { color: #000; }
.dark.scrolled .icon-btn { color: #b0b0b0; }
.dark.scrolled .icon-btn:hover { color: #fff; }

/* Search modal */
.search-overlay {
  position: fixed; inset: 0; z-index: 1000;
  background: rgba(0,0,0,0.4); backdrop-filter: blur(4px);
  display: flex; align-items: flex-start; justify-content: center;
  padding-top: 20vh;
}
.search-modal {
  display: flex; align-items: center; gap: 0;
  background: var(--blog-card); border-radius: 12px;
  box-shadow: 0 20px 60px rgba(0,0,0,0.2); width: 520px; max-width: 90vw;
  overflow: hidden; border: 1px solid var(--blog-border-light);
}
.search-modal-input {
  flex: 1; border: none; background: transparent;
  padding: 16px 20px; font-size: 16px; color: var(--blog-text);
  outline: none; font-family: inherit;
}
.search-modal-input::placeholder { color: var(--blog-text3); }
.search-modal-btn {
  background: none; border: none; cursor: pointer;
  padding: 16px 18px; color: var(--blog-text2);
  display: flex; align-items: center; transition: color .15s;
}
.search-modal-btn:hover { color: var(--blog-text); }

.search-fade-enter-active { transition: opacity .2s; }
.search-fade-leave-active { transition: opacity .15s; }
.search-fade-enter-from,
.search-fade-leave-to { opacity: 0; }
.search-fade-enter-active .search-modal { animation: slideDown .2s ease; }
@keyframes slideDown {
  from { transform: translateY(-20px); opacity: 0; }
  to { transform: translateY(0); opacity: 1; }
}

/* Theme pill */
.theme-pill {
  display: flex; background: rgba(255,255,255,0.15); border-radius: 22px; padding: 2px; gap: 1px;
  border: 1px solid rgba(255,255,255,0.2);
  transition: background .3s, border-color .3s;
}
.scrolled .theme-pill { background: #f0f1f3; border-color: #e4e7ed; }
.dark.scrolled .theme-pill { background: #333; border-color: #444; }

.pill-opt {
  width: 28px; height: 26px; border: none; background: transparent; border-radius: 20px;
  cursor: pointer; display: flex; align-items: center; justify-content: center;
  color: rgba(255,255,255,0.7); transition: all .2s;
}
.pill-opt:hover { color: #fff; }
.scrolled .pill-opt { color: #999; }
.scrolled .pill-opt:hover { color: #555; }
.dark.scrolled .pill-opt { color: #777; }
.dark.scrolled .pill-opt:hover { color: #bbb; }

.pill-opt.active { background: #fff; color: #303133; box-shadow: 0 1px 3px rgba(0,0,0,0.1); }
.scrolled .pill-opt.active { color: #303133; }
.dark.scrolled .pill-opt.active { background: #555; color: #fff; }

.mobile-btn { display: none; background: none; border: none; cursor: pointer; color: #fff; font-size: 22px; padding: 4px 8px; line-height: 1; }
.scrolled .mobile-btn { color: #303133; }
.dark.scrolled .mobile-btn { color: #e5e5e5; }

.nav-mobile {
  display: flex; flex-direction: column;
  background: rgba(255,255,255,0.97); backdrop-filter: blur(12px);
  padding: 8px 24px 16px; border-top: 1px solid #ebeef5;
}
.dark .nav-mobile { background: rgba(35,35,35,0.97); border-top-color: #333; }
.mobile-link { padding: 10px 0; font-size: 14px; color: #606266; text-decoration: none; border-bottom: 1px solid #f2f6fc; display: flex; align-items: center; gap: 6px; }
.dark .mobile-link { color: #b0b0b0; border-bottom-color: #333; }
.mobile-link:last-child { border-bottom: none; }
.mobile-link .iconfont { font-size: 15px; }

@media (max-width: 960px) {
  .nav-desktop { display: none; }
  .theme-pill { display: none; }
  .mobile-btn { display: flex; align-items: center; justify-content: center; }
  .header-inner { padding: 0 12px; }
  .site-title { font-size: 15px; }
}
</style>

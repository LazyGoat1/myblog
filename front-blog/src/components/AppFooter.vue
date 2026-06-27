<script setup lang="ts">
import { ref, onMounted } from 'vue'

const cfg = ref<Record<string, string>>({})

onMounted(async () => {
  try {
    const res = await fetch('/api/site/config/config')
    const json = await res.json()
    cfg.value = json?.data || json || {}
  } catch { /* keep defaults */ }
})
</script>

<template>
  <footer class="site-footer">
    <div class="footer-inner">
      <div class="footer-copy">
        {{ cfg.footer_copyright?.replace('{year}', String(new Date().getFullYear())).replace('{site_name}', cfg.site_name || 'MyBlog') || `© ${new Date().getFullYear()} ${cfg.site_name || 'MyBlog'}` }}
      </div>
      <div v-if="cfg.about_cc_text" class="footer-cc">{{ cfg.about_cc_text }}</div>
      <div class="footer-links">
        <a v-if="cfg.footer_email" :href="`mailto:${cfg.footer_email}`">Email</a>
        <span v-if="cfg.footer_email && cfg.footer_icp" class="sep">·</span>
        <span v-if="cfg.footer_icp">{{ cfg.footer_icp }}</span>
      </div>
    </div>
  </footer>
</template>

<style scoped>
.site-footer {
  background: var(--blog-card); border-top: 1px solid var(--blog-border-light);
  color: var(--blog-text3); margin-top: auto;
}
.footer-inner { text-align: center; padding: 16px 24px; }
.footer-copy { font-size: 12px; color: #c0c4cc; }
.footer-links { font-size: 12px; margin-top: 4px; color: #c0c4cc; }
.footer-links a { color: #b0b0b0; text-decoration: none; transition: color .2s; }
.footer-links a:hover { color: #606266; }
.footer-cc { font-size: 11px; color: #999; margin-bottom: 6px; }
.sep { margin: 0 6px; opacity: 0.4; }
</style>

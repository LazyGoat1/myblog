<script setup lang="ts">
import { onMounted, provide, ref } from 'vue'
import AppSidebar from '../components/AppSidebar.vue'
import type { AboutInfo } from '../types'
import * as api from '../api'
import { aboutInfo as mockAbout } from '../mock/data'

const aboutInfo = ref<AboutInfo | null>(null); const loading = ref(true)

const heroTitle = ref('')
const heroMeta = ref('')
provide('heroTitle', heroTitle)
provide('heroMeta', heroMeta)
onMounted(async () => {
  try { aboutInfo.value = await api.getAbout() } catch { aboutInfo.value = mockAbout;  }
  loading.value = false; heroTitle.value = '关于'
  loading.value = false; heroMeta.value = '关于我和这个博客'
})
</script>

<template>
  <div class="about-page">
    <div class="about-layout">
      <div class="about-main">
        <div v-if="loading" class="empty">加载中...</div><div v-else-if="aboutInfo" class="about-card">
          <!-- 关于我 -->
          <section class="about-section">
            <h3 class="section-title">
              <svg viewBox="0 0 24 24" width="17" height="17" fill="none" stroke="currentColor" stroke-width="2"><path d="M20 21v-2a4 4 0 00-4-4H8a4 4 0 00-4 4v2"/><circle cx="12" cy="7" r="4"/></svg>
              关于我
            </h3>
            <div class="section-body"><p>{{ aboutInfo.bio }}</p></div>
          </section>

          <!-- 技术栈 -->
          <section class="about-section">
            <h3 class="section-title">
              <svg viewBox="0 0 24 24" width="17" height="17" fill="none" stroke="currentColor" stroke-width="2"><polyline points="16 18 22 12 16 6"/><polyline points="8 6 2 12 8 18"/></svg>
              技术栈
            </h3>
            <div class="tags"><span v-for="t in aboutInfo.techStack" :key="t" class="tag">{{ t }}</span></div>
          </section>

          <!-- 技能 -->
          <section class="about-section">
            <h3 class="section-title">
              <svg viewBox="0 0 24 24" width="17" height="17" fill="none" stroke="currentColor" stroke-width="2"><line x1="18" y1="20" x2="18" y2="10"/><line x1="12" y1="20" x2="12" y2="4"/><line x1="6" y1="20" x2="6" y2="14"/></svg>
              技能
            </h3>
            <div v-for="s in aboutInfo.skills" :key="s.name" class="skill-row">
              <div class="skill-head"><span class="skill-name">{{ s.name }}</span><span class="skill-cat">{{ s.category }}</span></div>
              <div class="skill-bar"><div class="skill-fill" :style="{ width: s.level + '%' }"></div></div>
            </div>
          </section>

          <!-- 联系我 -->
          <section class="about-section">
            <h3 class="section-title">
              <svg viewBox="0 0 24 24" width="17" height="17" fill="none" stroke="currentColor" stroke-width="2"><path d="M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z"/><polyline points="22,6 12,13 2,6"/></svg>
              联系我
            </h3>
            <div class="contact-list">
              <div class="contact-item"><span class="contact-label">邮箱</span><span class="contact-value">{{ aboutInfo.email }}</span></div>
              <div class="contact-item"><span class="contact-label">GitHub</span><a :href="aboutInfo.github" target="_blank" class="contact-link">{{ aboutInfo.github }}</a></div>
              <div class="contact-item"><span class="contact-label">位置</span><span class="contact-value">{{ aboutInfo.location }}</span></div>
            </div>
          </section>

          <!-- 经历 -->
          <section class="about-section">
            <h3 class="section-title">
              <svg viewBox="0 0 24 24" width="17" height="17" fill="none" stroke="currentColor" stroke-width="2"><circle cx="12" cy="12" r="10"/><polyline points="12 6 12 12 16 14"/></svg>
              经历
            </h3>
            <div class="timeline">
              <div v-for="(item, i) in aboutInfo.timeline" :key="i" class="tl-item">
                <div class="tl-dot"></div>
                <div class="tl-info"><span class="tl-year">{{ item.year }}</span><h4>{{ item.title }}</h4><p>{{ item.description }}</p></div>
              </div>
            </div>
          </section>

        </div>
      </div>

      <AppSidebar />
    </div>
  </div>
</template>

<style scoped>
.about-page { width: 100%; }
.about-layout { display: flex; gap: 24px; align-items: flex-start; }
.about-main { flex: 1; min-width: 0; }

.about-card {
  background: var(--blog-card); border-radius: 10px;
  box-shadow: 0 2px 12px rgba(0,0,0,0.04); border: 1px solid var(--blog-border-light);
  overflow: hidden;
}

.about-section {
  padding: 24px 28px; border-bottom: 1px solid var(--blog-border-light);
}
.about-section--last {
  border-bottom: none; background: var(--blog-hover);
}

.section-title {
  font-size: 15px; font-weight: 700; margin: 0 0 14px;
  color: var(--blog-text); display: flex; align-items: center; gap: 7px;
}

.section-body { font-size: 14px; color: var(--blog-text2); line-height: 1.85; }
.section-body p { margin: 0; }

.tags { display: flex; flex-wrap: wrap; gap: 8px; }
.tag {
  background: var(--blog-hover); font-size: 13px; color: var(--blog-text2);
  padding: 5px 14px; border-radius: 6px; border: 1px solid var(--blog-border-light);
}

.skill-row { margin-bottom: 14px; }
.skill-row:last-child { margin-bottom: 0; }
.skill-head { display: flex; justify-content: space-between; margin-bottom: 6px; }
.skill-name { font-size: 13px; color: var(--blog-text2); }
.skill-cat { font-size: 11px; color: var(--blog-text3); }
.skill-bar { height: 5px; background: var(--blog-border-light); border-radius: 3px; overflow: hidden; }
.skill-fill { height: 100%; background: var(--blog-text); border-radius: 3px; transition: width .5s; }

.contact-list { display: flex; flex-direction: column; gap: 12px; }
.contact-item { display: flex; align-items: center; gap: 12px; font-size: 14px; }
.contact-label { flex-shrink: 0; width: 48px; font-size: 12px; color: var(--blog-text3); font-weight: 500; }
.contact-value { color: var(--blog-text); }
.contact-link { color: var(--blog-text); text-decoration: none; font-weight: 500; border-bottom: 1px dashed var(--blog-border); transition: border-color .2s; }
.contact-link:hover { border-bottom-style: solid; }

.timeline { position: relative; padding-left: 20px; }
.timeline::before { content: ''; position: absolute; left: 5px; top: 0; bottom: 0; width: 1px; background: var(--blog-border); }
.tl-item { position: relative; padding-bottom: 18px; }
.tl-item:last-child { padding-bottom: 0; }
.tl-dot { position: absolute; left: -16px; top: 5px; width: 9px; height: 9px; border-radius: 50%; background: var(--blog-text); border: 2px solid var(--blog-card); box-shadow: 0 0 0 2px var(--blog-text); }
.tl-year { font-size: 12px; color: var(--blog-text); font-weight: 600; }
.tl-info h4 { font-size: 15px; color: var(--blog-text); margin: 2px 0 4px; }
.tl-info p { font-size: 13px; color: var(--blog-text3); margin: 0; line-height: 1.6; }

.copyright-title { font-size: 13px; font-weight: 600; margin: 0 0 6px; color: var(--blog-text3); }
.copyright-text { font-size: 13px; color: var(--blog-text3); margin: 0; line-height: 1.7; }
.copyright-text strong { color: var(--blog-text2); font-weight: 600; }

@media (max-width: 960px) {
  .about-layout { flex-direction: column; }
}
@media (max-width: 600px) {
  .about-section { padding: 16px; }
}
</style>

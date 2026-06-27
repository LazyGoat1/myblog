<script setup lang="ts">
import { onMounted, provide, ref } from "vue";
import type { FriendLink } from "../types";
import * as api from "../api";
import { friendLinks as mockLinks } from "../mock/data";

const friendLinks = ref<FriendLink[]>([]);
const loading = ref(true);

const heroTitle = ref("");
const heroMeta = ref("");
provide("heroTitle", heroTitle);
provide("heroMeta", heroMeta);
onMounted(async () => {
  try {
    friendLinks.value = await api.getLinks();
  } catch {
    friendLinks.value = mockLinks;
  }
  loading.value = false;
  heroTitle.value = "友链";
  heroMeta.value = `${friendLinks.value.length} 位朋友`;
});

const gradients = ["#667eea,#764ba2", "#f093fb,#f5576c", "#4facfe,#00f2fe", "#43e97b,#38f9d7", "#fa709a,#fee140", "#a18cd1,#fbc2eb"];
</script>

<template>
  <div class="links-page">
    <div class="links-grid">
      <a v-for="(link, i) in friendLinks" :key="link.id" :href="link.url" target="_blank" rel="noopener" class="link-card">
        <div class="link-avatar" :style="!link.avatar ? { background: `linear-gradient(135deg, ${gradients[i % gradients.length]})` } : {}">
          <img v-if="link.avatar" :src="link.avatar" :alt="link.name" class="avatar-img" />
          <span v-else>{{ link.name[0] }}</span>
        </div>
        <div class="link-info">
          <h3 class="link-name">{{ link.name }}</h3>
          <p class="link-desc">{{ link.description }}</p>
        </div>
      </a>
    </div>
    <div v-if="loading" class="empty">加载中...</div>
    <div v-else-if="!friendLinks.length" class="empty">暂无友链</div>
  </div>
</template>

<style scoped>
.links-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(320px, 1fr));
  gap: 14px;
}
.link-card {
  display: flex;
  gap: 14px;
  align-items: center;
  background: var(--blog-card);
  border-radius: 8px;
  padding: 18px 20px;
  border: 1px solid var(--blog-border-light);
  text-decoration: none;
  transition:
    box-shadow 0.15s,
    transform 0.15s;
}
.link-card:hover {
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.06);
  transform: translateY(-2px);
}
.link-avatar {
  width: 48px;
  height: 48px;
  border-radius: 50%;
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #fff;
  font-size: 20px;
  font-weight: 700;
  overflow: hidden;
}
.avatar-img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}
.link-info {
  flex: 1;
  min-width: 0;
}
.link-name {
  font-size: 15px;
  font-weight: 650;
  color: var(--blog-text);
  margin: 0 0 4px;
}
.link-desc {
  font-size: 13px;
  color: var(--blog-text3);
  margin: 0;
  line-height: 1.5;
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}
.empty {
  text-align: center;
  padding: 60px 0;
  color: var(--blog-text3);
}

.link-card:hover .link-name {
  color: var(--accent);
}
</style>

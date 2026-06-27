<script setup lang="ts">
import { ref } from "vue";
import { onMounted } from "vue";
import { useRouter } from "vue-router";
import type { Article } from "../types";
import * as api from "../api";
import { getArchiveGroups as mockArchive } from "../mock/data";
import { fmtDateTime } from "../utils/format";

const router = useRouter();
type ArchiveGroup = { year: number; months: { month: number; articles: Article[] }[] };
const groups = ref<ArchiveGroup[]>([]);
/** 折叠的月份集合: "year-month" */
const collapsed = ref(new Set<string>());

onMounted(async () => {
  try { groups.value = await api.getArchiveGroups(); }
  catch { groups.value = mockArchive(); }
  // 默认全部折叠
  groups.value.forEach(g => g.months.forEach(m => collapsed.value.add(`${g.year}-${m.month}`)));
});

function toggleMonth(year: number, month: number) {
  const key = `${year}-${month}`;
  if (collapsed.value.has(key)) collapsed.value.delete(key);
  else collapsed.value.add(key);
  collapsed.value = new Set(collapsed.value); // trigger reactivity
}

const months = ["1月", "2月", "3月", "4月", "5月", "6月", "7月", "8月", "9月", "10月", "11月", "12月"];
</script>

<template>
  <div>
    <div v-for="g in groups" :key="g.year" class="yb">
      <h2 class="y">{{ g.year }}</h2>
      <div v-for="m in g.months" :key="m.month" class="mb">
        <h3 class="mo" @click="toggleMonth(g.year, m.month)">
          <span class="mo-toggle">{{ collapsed.has(`${g.year}-${m.month}`) ? '▸' : '▾' }}</span>
          {{ months[m.month - 1] }}
          <span class="mo-count">{{ m.articles.length }} 篇</span>
        </h3>
        <div v-if="!collapsed.has(`${g.year}-${m.month}`)">
          <div v-for="a in m.articles" :key="a.id" class="ai" @click="router.push({ name: 'ArticleDetail', params: { id: a.id } })">
            <span class="ad">{{ fmtDateTime(a.createdAt) }}</span>
            <span class="at">{{ a.title }}</span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.yb { margin-bottom: 28px; }
.y { font-family: var(--blog-serif); font-size: 20px; font-weight: 700; color: #303133; margin: 0 0 12px; }
.mb { margin-bottom: 14px; }
.mo {
  font-size: 14px; font-weight: 600; color: #909399; margin: 0 0 8px;
  cursor: pointer; user-select: none; display: flex; align-items: center; gap: 6px;
}
.mo:hover { color: var(--blog-text); }
.mo-toggle { font-size: 10px; width: 14px; }
.mo-count { font-size: 12px; font-weight: 400; color: #b0b0b0; }
.ai { display: flex; gap: 16px; padding: 8px 12px; cursor: pointer; border-radius: 6px; transition: background .12s; }
.ai:hover { background: #f5f7fa; }
.ad { font-size: 12px; color: #b0b0b0; white-space: nowrap; min-width: 80px; }
.at { font-size: 14px; color: #606266; overflow: hidden; text-overflow: ellipsis; white-space: nowrap; }
.ai:hover .at { color: var(--accent); }
</style>

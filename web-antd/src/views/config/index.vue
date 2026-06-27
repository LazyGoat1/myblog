<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue';
import { message } from 'ant-design-vue';
import { PlusOutlined, DeleteOutlined } from '@ant-design/icons-vue';
import { getConfigByGroup, saveConfig, type SiteConfigDto } from '@/api/config';
import http from '@/api/request';

const loading = ref(false);
const groups = ref<Record<string, SiteConfigDto[]>>({});
const activeGroup = ref('general');
const groupLabels: Record<string, string> = { general: '通用', profile: '个人信息', hero: '首页横幅', appearance: '外观', navigation: '导航', footer: '页脚', seo: 'SEO' };
const token = ref(localStorage.getItem('accessToken') || '');

/** 导航菜单编辑器 */
const navModalVisible = ref(false);
const navItems = reactive<{ label: string; path: string; icon: string; enabled: boolean }[]>([]);

// 导航 JSON 预览
const navJson = computed(() => JSON.stringify(navItems.filter(i => i.enabled).map(({ label, path, icon }) => ({ label, path, icon }))));

function openNavEditor() {
  const item = groups.value['navigation']?.find(i => i.key === 'nav_items');
  if (!item) return;
  try { navItems.splice(0, navItems.length, ...JSON.parse(item.value).map((n: any) => ({ ...n, enabled: true }))); }
  catch { navItems.splice(0, navItems.length); }
  navModalVisible.value = true;
}
function addNavItem() { navItems.push({ label: '', path: '/', icon: 'icon-', enabled: true }); }
function removeNavItem(i: number) { navItems.splice(i, 1); }
function saveNavItems() {
  const item = groups.value['navigation']?.find(i => i.key === 'nav_items');
  if (item) { item.value = navJson.value; message.success('导航已更新，请保存'); }
  navModalVisible.value = false;
}

onMounted(async () => {
  loading.value = true;
  try {
    const keys = Object.keys(groupLabels);
    const results = await Promise.all(keys.map(k => getConfigByGroup(k).catch(() => [])));
    keys.forEach((k, i) => groups.value[k] = results[i] ?? []);
  } finally { loading.value = false; }
});

async function handleUpload(info: any, item: SiteConfigDto) {
  if (info.file.status === 'done') {
    const url = info.file.response?.data?.url;
    if (url) { item.value = url; message.success('上传成功'); }
  }
  if (info.file.status === 'error') message.error('上传失败');
}
function beforeUpload(file: File) { const ok = file.type.startsWith('image/'); if (!ok) message.error('只支持图片'); return ok; }

async function handleSave(group: string) {
  await saveConfig(groups.value[group] || []);
  message.success('配置已保存');
}
async function handleReset() {
  await http.delete('/api/site/config/admin/reset');
  message.success('已重置，刷新页面'); location.reload();
}
</script>

<template>
  <div>
    <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px">
      <h3 style="margin:0">站点配置</h3>
      <a-popconfirm title="重置为默认值？" @confirm="handleReset"><a-button danger size="small">重置默认</a-button></a-popconfirm>
    </div>
    <a-card :loading="loading">
      <a-tabs v-model:activeKey="activeGroup">
        <a-tab-pane v-for="(label, key) in groupLabels" :key="key" :tab="label">
          <a-form layout="vertical">
            <a-form-item v-for="item in groups[key]" :key="item.key" :label="item.description" :help="`键: ${item.key}`">
              <!-- 导航菜单专用编辑器 -->
              <template v-if="item.key === 'nav_items'">
                <a-button type="dashed" @click="openNavEditor">📋 编辑导航菜单（当前 {{ (()=>{ try{return JSON.parse(item.value).length}catch{return 0} })() }} 项）</a-button>
              </template>
              <!-- URL 类型：上传+输入+预览 -->
              <template v-else-if="item.valueType === 'url'">
                <div style="display:flex;gap:8px">
                  <a-upload name="file" action="/api/upload/image" :headers="{ Authorization: `Bearer ${token}` }" :show-upload-list="false" :before-upload="beforeUpload" @change="(info: any) => handleUpload(info, item)">
                    <a-button size="small">🖼 上传</a-button>
                  </a-upload>
                  <a-input v-model:value="item.value" placeholder="或输入URL" />
                </div>
                <img v-if="item.value && item.valueType==='url'" :src="item.value" style="max-height:80px;border-radius:6px;margin-top:8px" />
              </template>
              <!-- JSON / 颜色 / 数字 / 文本 -->
              <a-textarea v-else-if="item.valueType === 'json'" v-model:value="item.value" :rows="4" />
              <a-input v-else-if="item.valueType === 'color'" v-model:value="item.value" type="color" style="width:60px" />
              <a-input-number v-else-if="item.valueType === 'number'" v-model:value="item.value" style="width:200px" />
              <a-input v-else v-model:value="item.value" />
            </a-form-item>
            <a-form-item><a-button type="primary" @click="handleSave(key)">保存 {{ label }} 配置</a-button></a-form-item>
          </a-form>
        </a-tab-pane>
      </a-tabs>
    </a-card>

    <!-- 导航菜单编辑器弹窗 -->
    <a-modal v-model:open="navModalVisible" title="编辑导航菜单" :width="800" @ok="saveNavItems" ok-text="确认修改">
      <a-row :gutter="8">
        <!-- 左侧：编辑区 -->
        <a-col :span="14">
          <div style="max-height:400px;overflow-y:auto">
            <div v-for="(item, i) in navItems" :key="i" style="display:flex;gap:6px;align-items:center;margin-bottom:8px;padding:8px;background:#fafafa;border-radius:6px">
              <a-switch v-model:checked="item.enabled" size="small" />
              <a-input v-model:value="item.label" placeholder="名称" size="small" style="width:70px" />
              <a-input v-model:value="item.path" placeholder="路径" size="small" style="width:100px" />
              <a-input v-model:value="item.icon" placeholder="图标" size="small" style="width:80px" />
              <a-button size="small" danger @click="removeNavItem(i)"><DeleteOutlined /></a-button>
            </div>
          </div>
          <a-button type="dashed" block size="small" @click="addNavItem" style="margin-top:8px"><PlusOutlined /> 添加导航项</a-button>
        </a-col>
        <!-- 右侧：JSON 预览 -->
        <a-col :span="10">
          <div style="background:#1a1a2e;color:#e4c76b;border-radius:8px;padding:12px;font-family:monospace;font-size:12px;max-height:400px;overflow-y:auto;white-space:pre-wrap">{{ navJson }}</div>
        </a-col>
      </a-row>
    </a-modal>
  </div>
</template>

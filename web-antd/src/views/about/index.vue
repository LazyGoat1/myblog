<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue';
import { message } from 'ant-design-vue';
/* @ts-ignore */
import { PlusOutlined, DeleteOutlined, UserOutlined, GithubOutlined, MailOutlined, EnvironmentOutlined, FileImageOutlined } from '@ant-design/icons-vue';
import { getAbout, saveAbout, type AboutDto } from '@/api/about';
import http from '@/api/request';

const loading = ref(false);
const uploadLoading = ref(false);
const pendingFile = ref<File | null>(null); // 待上传的文件
const previewUrl = ref(''); // 本地预览 URL
const token = ref(localStorage.getItem('accessToken') || '');
const form = reactive<AboutDto>({ name: '', avatar: '', title: '', bio: '', techStack: [], github: '', email: '', website: '', location: '', skills: [], timeline: [] });

function beforeUpload(file: File) {
  if (!file.type.startsWith('image/')) { message.error('只支持图片'); return false; }
  pendingFile.value = file;
  previewUrl.value = URL.createObjectURL(file); // 本地预览
  return false; // 阻止自动上传
}
function clearAvatar() { pendingFile.value = null; previewUrl.value = ''; form.avatar = ''; }
const techInput = ref('');
const activeTab = ref('basic');

onMounted(async () => {
  try { const data = await getAbout(); if (data) Object.assign(form, data); } catch { /* 首次 */ }
});

async function handleSubmit() {
  loading.value = true;
  try {
    // 先上传头像（如果有新文件）
    if (pendingFile.value) {
      uploadLoading.value = true;
      const fd = new FormData(); fd.append('file', pendingFile.value);
      const res = await http.post<{ url: string }>('/api/upload/image', fd, { headers: { 'Content-Type': 'multipart/form-data' } });
      form.avatar = res?.url || '';
      uploadLoading.value = false;
    }
    await saveAbout({ ...form });
    pendingFile.value = null; previewUrl.value = '';
    message.success('保存成功');
  } finally { loading.value = false; uploadLoading.value = false; }
}
function addTech() { if (techInput.value) { form.techStack.push(techInput.value); techInput.value = ''; } }
function addSkill() { form.skills.push({ name: '', level: 80, category: '' }); }
function addTimeline() { form.timeline.push({ year: '', title: '', description: '' }); }
</script>

<template>
  <div>
    <div class="page-header">
      <a-button type="primary" :loading="loading" @click="handleSubmit">保存</a-button>
    </div>

    <a-row :gutter="24">
      <!-- 左侧预览卡片（sticky 固定） -->
      <a-col :span="6" style="position:sticky;top:80px;align-self:flex-start">
        <a-card class="preview-card" :body-style="{ padding: '32px 24px', textAlign: 'center' }">
          <a-avatar :size="80" :src="form.avatar" :style="{ backgroundColor: '#7c3aed' }">
            <template #icon><UserOutlined /></template>
          </a-avatar>
          <h2 style="margin:16px 0 4px">{{ form.name || '姓名' }}</h2>
          <p style="color:#909399;margin:0">{{ form.title || '头衔' }}</p>

          <a-divider />

          <div class="info-links">
            <a v-if="form.github" :href="form.github" target="_blank" class="info-link"><GithubOutlined /> {{ form.github }}</a>
            <span v-else class="info-link" style="color:#ccc"><GithubOutlined /> 未填写GitHub</span>
            <a v-if="form.email" :href="`mailto:${form.email}`" class="info-link"><MailOutlined /> {{ form.email }}</a>
            <span v-else class="info-link" style="color:#ccc"><MailOutlined /> 未填写邮箱</span>
            <span v-if="form.location" class="info-link"><EnvironmentOutlined /> {{ form.location }}</span>
          </div>
        </a-card>
      </a-col>

      <!-- 右侧编辑区 -->
      <a-col :span="18">
        <a-card :body-style="{ padding: '0' }">
          <a-tabs v-model:activeKey="activeTab" style="padding:0 24px">
            <!-- 基本信息 -->
            <a-tab-pane key="basic" tab="基本信息">
              <a-form :model="form" layout="vertical" style="max-width:600px;padding-top:16px">
                <a-row :gutter="16">
                  <a-col :span="12"><a-form-item label="姓名"><a-input v-model:value="form.name" placeholder="你的名字" /></a-form-item></a-col>
                  <a-col :span="12"><a-form-item label="头衔"><a-input v-model:value="form.title" placeholder="全栈开发者 · 技术博主" /></a-form-item></a-col>
                </a-row>
                <a-form-item label="头像">
                  <div style="display:flex;gap:12px;align-items:center">
                    <a-upload :before-upload="beforeUpload" :show-upload-list="false" accept="image/*">
                      <a-button><FileImageOutlined /> 选择图片</a-button>
                    </a-upload>
                    <span v-if="pendingFile" style="color:#10b981;font-size:13px">已选择：{{ pendingFile.name }}（提交时上传）</span>
                    <a-button v-if="pendingFile || form.avatar" size="small" @click="clearAvatar">清除</a-button>
                  </div>
                  <div v-if="form.avatar || previewUrl" style="margin-top:8px;display:flex;align-items:center;gap:12px">
                    <img :src="previewUrl || form.avatar" style="max-height:80px;border-radius:8px" />
                    <span style="font-size:12px;color:#999;word-break:break-all">{{ form.avatar || '本地预览' }}</span>
                  </div>
                </a-form-item>
                <a-form-item label="个人简介"><a-textarea v-model:value="form.bio" :rows="3" placeholder="简单介绍一下自己..." /></a-form-item>
                <a-form-item label="个人网站"><a-input v-model:value="form.website" placeholder="https://..." /></a-form-item>
                <a-row :gutter="16">
                  <a-col :span="8"><a-form-item label="GitHub"><a-input v-model:value="form.github" placeholder="用户名或URL" /></a-form-item></a-col>
                  <a-col :span="8"><a-form-item label="邮箱"><a-input v-model:value="form.email" /></a-form-item></a-col>
                  <a-col :span="8"><a-form-item label="位置"><a-input v-model:value="form.location" placeholder="北京 · 中国" /></a-form-item></a-col>
                </a-row>
              </a-form>
            </a-tab-pane>

            <!-- 技术栈 -->
            <a-tab-pane key="tech" tab="技术栈">
              <div style="padding-top:16px">
                <a-space style="margin-bottom:16px">
                  <a-input v-model:value="techInput" placeholder="输入技术名称" style="width:240px" @press-enter="addTech" />
                  <a-button @click="addTech" type="dashed"><PlusOutlined /> 添加</a-button>
                </a-space>
                <div style="min-height:80px">
                  <a-tag v-for="(t, i) in form.techStack" :key="i" closable @close="form.techStack.splice(i, 1)" color="purple" style="margin:4px;font-size:14px;padding:4px 12px">{{ t }}</a-tag>
                  <span v-if="!form.techStack.length" style="color:#ccc">还没有添加任何技术</span>
                </div>
              </div>
            </a-tab-pane>

            <!-- 技能 -->
            <a-tab-pane key="skills" tab="专业技能">
              <div style="padding-top:16px">
                <a-button @click="addSkill" type="dashed" style="margin-bottom:16px"><PlusOutlined /> 添加技能</a-button>
                <a-table :data-source="form.skills" :pagination="false" size="small" :row-key="(_r:any, i:number) => i">
                  <a-table-column title="技能名称" key="name">
                    <template #default="{ record, index }"><a-input v-model:value="form.skills[index].name" placeholder="技能名称" size="small" /></template>
                  </a-table-column>
                  <a-table-column title="熟练度" key="level" width="200">
                    <template #default="{ record, index }">
                      <a-input-number v-model:value="form.skills[index].level" :min="0" :max="100" size="small" style="width:120px" />
                      <a-progress :percent="record.level" size="small" style="width:160px;margin-left:8px" />
                    </template>
                  </a-table-column>
                  <a-table-column title="分类" key="category" width="150">
                    <template #default="{ record, index }"><a-input v-model:value="form.skills[index].category" placeholder="分类" size="small" /></template>
                  </a-table-column>
                  <a-table-column key="action" width="60">
                    <template #default="{ index }"><a-button size="small" danger @click="form.skills.splice(index, 1)"><DeleteOutlined /></a-button></template>
                  </a-table-column>
                </a-table>
              </div>
            </a-tab-pane>

            <!-- 经历时间线 -->
            <a-tab-pane key="timeline" tab="个人经历">
              <div style="padding-top:16px">
                <a-button @click="addTimeline" type="dashed" style="margin-bottom:16px"><PlusOutlined /> 添加经历</a-button>
                <a-timeline>
                  <a-timeline-item v-for="(t, i) in form.timeline" :key="i">
                    <template #dot>
                      <a-tag color="purple">{{ t.year || '年份' }}</a-tag>
                    </template>
                    <div style="display:flex;align-items:center;gap:8px;margin-bottom:8px">
                      <a-input v-model:value="form.timeline[i].title" placeholder="事件标题" size="small" style="width:200px;font-weight:bold" />
                      <a-input v-model:value="form.timeline[i].year" placeholder="年份" size="small" style="width:100px" />
                      <a-button size="small" danger @click="form.timeline.splice(i, 1)"><DeleteOutlined /></a-button>
                    </div>
                    <a-textarea v-model:value="form.timeline[i].description" placeholder="描述" :rows="2" size="small" />
                  </a-timeline-item>
                </a-timeline>
              </div>
            </a-tab-pane>
          </a-tabs>
        </a-card>
      </a-col>
    </a-row>
  </div>
</template>

<style scoped>
.page-header { display:flex; justify-content:space-between; align-items:center; margin-bottom:24px }
.preview-card { border-radius:12px; box-shadow:0 2px 12px rgba(0,0,0,0.06); position:sticky; top:80px }
.info-links { display:flex; flex-direction:column; gap:12px; text-align:left }
.info-link { display:flex; align-items:center; gap:8px; color:#606266; font-size:13px; padding:6px 12px; border-radius:6px; transition:background 0.2s }
.info-link:hover { background:#f5f5f5; color:#7c3aed }
</style>

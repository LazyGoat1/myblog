<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue';
import { message } from 'ant-design-vue';
import { PlusOutlined } from '@ant-design/icons-vue';
import { getLinks, createLink, updateLink, deleteLink, type FriendLinkDto } from '@/api/link';
import { uploadImageApi } from '@/api/upload';

const loading = ref(false); const list = ref<FriendLinkDto[]>([]);
const modalVisible = ref(false); const isEdit = ref(false);
const submitting = ref(false);

/** 表单数据 */
const form = reactive({ id: '', name: '', url: '', avatar: '', description: '' });
/** 本地选择的图片文件（未上传） */
const avatarFile = ref<File | null>(null);
/** 本地预览图片 URL（blob URL） */
const avatarPreview = ref('');

const gradients = ['#667eea,#764ba2','#f093fb,#f5576c','#4facfe,#00f2fe','#43e97b,#38f9d7','#fa709a,#fee140','#a18cd1,#fbc2eb'];

const columns = [
  { title: '头像', key: 'avatar', width: 64 },
  { title: '名称', dataIndex: 'name', key: 'name', width: 100 },
  { title: 'URL', dataIndex: 'url', key: 'url', ellipsis: true },
  { title: '描述', dataIndex: 'description', key: 'description', ellipsis: true },
  { title: '操作', key: 'action', width: 150 },
];

async function loadData() { loading.value = true; try { list.value = await getLinks(); } finally { loading.value = false; } }

function openCreate() {
  isEdit.value = false;
  form.id = ''; form.name = ''; form.url = ''; form.avatar = ''; form.description = '';
  avatarFile.value = null; avatarPreview.value = '';
  modalVisible.value = true;
}

function openEdit(r: FriendLinkDto) {
  isEdit.value = true;
  Object.assign(form, r);
  avatarFile.value = null;
  avatarPreview.value = r.avatar || '';  // 编辑时显示已有的头像
  modalVisible.value = true;
}

/** 选择本地图片 — 仅本地预览，不请求后端 */
function handleFileChange(info: any) {
  const file = info.file.originFileObj || info.file;
  if (!file) return;
  avatarFile.value = file;
  // 生成本地 blob URL 用于预览
  avatarPreview.value = URL.createObjectURL(file);
}

/** 统一提交：先上传图片（如有新文件），再提交友链数据 */
async function handleSubmit() {
  submitting.value = true;
  try {
    let avatarUrl = form.avatar;

    // 如果有新选的本地图片 → 先上传到 Minio
    if (avatarFile.value) {
      const res = await uploadImageApi(avatarFile.value);
      avatarUrl = res.url;
      form.avatar = avatarUrl;
    }

    const data = { name: form.name, url: form.url, avatar: avatarUrl, description: form.description };
    if (isEdit.value) { await updateLink(form.id, data); message.success('更新成功'); }
    else { await createLink(data); message.success('添加成功'); }

    modalVisible.value = false;
    loadData();
  } catch (e: any) { message.error(e.message || '提交失败'); }
  finally { submitting.value = false; }
}

async function handleDelete(id: string) { await deleteLink(id); message.success('已删除'); loadData(); }

onMounted(loadData);
</script>

<template>
  <div>
    <div style="margin-bottom:16px;display:flex;justify-content:flex-end">
      <a-button type="primary" @click="openCreate"><PlusOutlined /> 添加友链</a-button>
    </div>

    <a-table :columns="columns" :data-source="list" :loading="loading" row-key="id" size="middle">
      <template #bodyCell="{ column, record, index }">
        <template v-if="column.key === 'avatar'">
          <div class="t-avatar" :style="!record.avatar ? { background: `linear-gradient(135deg, ${gradients[index % gradients.length]})` } : {}">
            <img v-if="record.avatar" :src="record.avatar" class="t-avatar-img" />
            <span v-else>{{ record.name?.[0] }}</span>
          </div>
        </template>
        <template v-if="column.key === 'action'">
          <a-space>
            <a-button size="small" @click="openEdit(record)">编辑</a-button>
            <a-popconfirm title="确认删除？" @confirm="handleDelete(record.id)">
              <a-button size="small" danger>删除</a-button>
            </a-popconfirm>
          </a-space>
        </template>
      </template>
    </a-table>

    <!-- 添加/编辑弹窗 -->
    <a-modal v-model:open="modalVisible" :title="isEdit ? '编辑友链' : '添加友链'" :width="520"
      :confirm-loading="submitting" @ok="handleSubmit" ok-text="提交">
      <a-form :model="form" layout="vertical">
        <a-form-item label="名称" required><a-input v-model:value="form.name" placeholder="站点名称" /></a-form-item>
        <a-form-item label="URL" required><a-input v-model:value="form.url" placeholder="https://..." /></a-form-item>
        <a-form-item label="描述"><a-textarea v-model:value="form.description" :rows="2" placeholder="简短介绍" /></a-form-item>

        <!-- 头像：本地选择预览 + 手动输入URL -->
        <a-form-item label="头像">
          <a-space align="start">
            <a-upload
              :before-upload="() => false"
              :show-upload-list="false"
              accept="image/*"
              @change="handleFileChange"
            >
              <a-button>选择图片</a-button>
            </a-upload>
            <a-input v-model:value="form.avatar" placeholder="或手动输入头像URL" allow-clear style="width:200px" />
          </a-space>
        </a-form-item>

        <!-- 实时预览卡片 -->
        <a-form-item label="预览效果">
          <div class="preview-card">
            <div class="pv-avatar" :style="!avatarPreview && !form.avatar ? { background: `linear-gradient(135deg, ${gradients[0]})` } : {}">
              <img v-if="avatarPreview" :src="avatarPreview" class="pv-avatar-img" />
              <img v-else-if="form.avatar" :src="form.avatar" class="pv-avatar-img" />
              <span v-else>{{ form.name?.[0] || '?' }}</span>
            </div>
            <div class="pv-info">
              <div class="pv-name">{{ form.name || '站点名称' }}</div>
              <div class="pv-desc">{{ form.description || '简短介绍' }}</div>
              <div class="pv-url">{{ form.url || 'https://...' }}</div>
            </div>
          </div>
          <div style="color:#94a3b8;font-size:12px;margin-top:4px">
            {{ avatarFile ? '新图片将在提交时自动上传' : '' }}
          </div>
        </a-form-item>
      </a-form>
    </a-modal>
  </div>
</template>

<style scoped>
.t-avatar { width: 36px; height: 36px; border-radius: 50%; display: flex; align-items: center; justify-content: center; color: #fff; font-size: 15px; font-weight: 600; overflow: hidden; }
.t-avatar-img { width: 100%; height: 100%; object-fit: cover; }
.preview-card { display: flex; gap: 12px; align-items: center; padding: 14px; border-radius: 8px; border: 1px solid #e5e7eb; background: #fafafa; }
.pv-avatar { width: 44px; height: 44px; border-radius: 50%; display: flex; align-items: center; justify-content: center; color: #fff; font-size: 18px; font-weight: 700; flex-shrink: 0; overflow: hidden; }
.pv-avatar-img { width: 100%; height: 100%; object-fit: cover; }
.pv-name { font-size: 15px; font-weight: 600; color: #1f2937; }
.pv-desc { font-size: 12px; color: #9ca3af; margin: 2px 0; }
.pv-url { font-size: 11px; color: #a78bfa; }
</style>

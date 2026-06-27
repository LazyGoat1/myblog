<script setup lang="ts">
/* @ts-ignore */
import { BellOutlined, LogoutOutlined, UserOutlined, LockOutlined, MenuFoldOutlined, MenuUnfoldOutlined } from '@ant-design/icons-vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/store/auth';

const props = defineProps<{ breadcrumbs: { name: string; path?: string }[]; collapsed: boolean }>();
const emit = defineEmits<{ toggle: []; changePassword: [] }>();
const router = useRouter();
const auth = useAuthStore();
function doLogout() { auth.logout(); router.push('/login'); }
</script>

<template>
  <a-layout-header class="app-header">
    <div class="header-left">
      <component :is="collapsed ? MenuUnfoldOutlined : MenuFoldOutlined" class="trigger-icon" @click="emit('toggle')" />
      <a-breadcrumb>
        <a-breadcrumb-item v-for="(b,i) in breadcrumbs" :key="i">
          <router-link v-if="b.path && i < breadcrumbs.length - 1" :to="b.path" class="bc-link">{{ b.name }}</router-link>
          <span v-else class="bc-curr">{{ b.name }}</span>
        </a-breadcrumb-item>
      </a-breadcrumb>
    </div>
    <div class="header-right">
      <BellOutlined class="header-icon" />
      <a-dropdown placement="bottomRight">
        <span class="header-user">
          <a-avatar size="small" :style="{ backgroundColor: '#7c3aed' }"><template #icon><UserOutlined /></template></a-avatar>
          <span>{{ auth.user?.nickname || auth.user?.username || '管理员' }}</span>
        </span>
        <template #overlay>
          <a-menu @click="({ key }: { key: string }) => { if (key === 'logout') doLogout(); else router.push('/change-password'); }">
            <a-menu-item key="password"><LockOutlined style="margin-right:8px" />修改密码</a-menu-item>
            <a-menu-item key="logout"><LogoutOutlined /><span style="margin-left:8px">退出登录</span></a-menu-item>
          </a-menu>
        </template>
      </a-dropdown>
    </div>
  </a-layout-header>
</template>

<style scoped>
.app-header { background:#fff;padding:0 24px;display:flex;align-items:center;justify-content:space-between;height:56px;line-height:56px;border-bottom:1px solid #f0f0f0; }
.header-left { display:flex;align-items:center;gap:16px; }
.trigger-icon { font-size:18px;cursor:pointer;color:#555; }
.trigger-icon:hover { color:#7c3aed; }
.bc-link { color:#666; }
.bc-curr { color:#333;font-weight:500; }
.header-right { display:flex;align-items:center;gap:16px; }
.header-icon { font-size:18px;color:#555;cursor:pointer; }
.header-icon:hover { color:#7c3aed; }
.header-user { display:flex;align-items:center;gap:8px;cursor:pointer;padding:4px 8px;border-radius:6px;transition:background .2s;font-size:13px;color:#333; }
.header-user:hover { background:#f5f5f5; }
</style>

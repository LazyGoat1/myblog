<script setup lang="ts">
import { reactive, ref } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/store/auth';

const router = useRouter();
const auth = useAuthStore();
const loading = ref(false);
const form = reactive({ username: 'admin', password: 'admin123' });

async function handleSubmit() {
  loading.value = true;
  try { await auth.login(form); router.push('/dashboard'); } finally { loading.value = false; }
}
</script>

<template>
  <div class="login-page">
    <div class="login-box">
      <h1 class="login-logo">Blog</h1>
      <p class="login-desc">博客管理系统</p>
      <a-form :model="form" @finish="handleSubmit" class="login-form">
        <a-form-item name="username" :rules="[{ required: true, message: '请输入用户名' }]">
          <a-input v-model:value="form.username" placeholder="用户名" class="login-input" />
        </a-form-item>
        <a-form-item name="password" :rules="[{ required: true, message: '请输入密码' }]">
          <a-input-password v-model:value="form.password" placeholder="密码" class="login-input" />
        </a-form-item>
        <a-form-item>
          <a-button html-type="submit" class="login-btn" :loading="loading" block>登录</a-button>
        </a-form-item>
      </a-form>
    </div>
  </div>
</template>

<style scoped>
.login-page {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  background: #f8f9fa;
}

.login-box {
  width: 360px;
  padding: 48px 40px 36px;
  background: #fff;
  border-radius: 2px;
  box-shadow: 0 1px 3px rgba(0,0,0,0.06), 0 8px 24px rgba(0,0,0,0.04);
}

.login-logo {
  text-align: center;
  font-size: 28px;
  font-weight: 700;
  color: #1a1a1a;
  margin: 0 0 4px;
  letter-spacing: -0.5px;
}

.login-desc {
  text-align: center;
  font-size: 13px;
  color: #999;
  margin: 0 0 32px;
}

.login-form :deep(.ant-form-item) {
  margin-bottom: 20px;
}

.login-input {
  height: 44px;
  border-radius: 2px;
  font-size: 14px;
}

.login-input:focus,
.login-input:hover {
  border-color: #1a1a1a;
  box-shadow: none;
}

.login-btn {
  height: 44px;
  border-radius: 2px;
  background: #1a1a1a;
  border-color: #1a1a1a;
  color: #fff;
  font-size: 14px;
  letter-spacing: 2px;
}

.login-btn:hover,
.login-btn:focus {
  background: #333;
  border-color: #333;
  color: #fff;
}

/* 去掉 antd 默认蓝色主题 */
:deep(.ant-input-password) { border-radius: 2px; }
:deep(.ant-input-affix-wrapper:focus, .ant-input-affix-wrapper-focused) {
  border-color: #1a1a1a;
  box-shadow: none;
}
:deep(.ant-input:focus) { border-color: #1a1a1a; box-shadow: none; }
</style>

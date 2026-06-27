<script setup lang="ts">
import { reactive, ref } from 'vue';
import { useRouter } from 'vue-router';
import { message } from 'ant-design-vue';
import http from '@/api/request';

const router = useRouter();
const loading = ref(false);
const form = reactive({ oldPassword: '', newPassword: '', confirmPassword: '' });

async function handleSubmit() {
  if (form.newPassword !== form.confirmPassword) { message.error('两次密码不一致'); return; }
  if (form.newPassword.length < 6) { message.error('新密码至少6位'); return; }
  loading.value = true;
  try {
    await http.post('/api/auth/change-password', { oldPassword: form.oldPassword, newPassword: form.newPassword });
    message.success('密码修改成功');
    router.push('/dashboard');
  } catch (e: any) {
    message.error(e?.message || '修改失败');
  } finally { loading.value = false; }
}
</script>

<template>
  <div style="max-width:400px;margin:0 auto">
    <h3 style="margin-bottom:24px">修改密码</h3>
    <a-form :model="form" layout="vertical" @finish="handleSubmit">
      <a-form-item label="旧密码" name="oldPassword" :rules="[{ required: true, message: '请输入旧密码' }]">
        <a-input-password v-model:value="form.oldPassword" placeholder="输入旧密码" />
      </a-form-item>
      <a-form-item label="新密码" name="newPassword" :rules="[{ required: true, min: 6, message: '至少6位' }]">
        <a-input-password v-model:value="form.newPassword" placeholder="至少6位" />
      </a-form-item>
      <a-form-item label="确认密码" name="confirmPassword" :rules="[{ required: true, message: '请再输一次' }]">
        <a-input-password v-model:value="form.confirmPassword" placeholder="再次输入新密码" />
      </a-form-item>
      <a-form-item>
        <a-space>
          <a-button type="primary" html-type="submit" :loading="loading" style="background:#1a1a1a;border-color:#1a1a1a">确认修改</a-button>
          <a-button @click="router.push('/dashboard')">取消</a-button>
        </a-space>
      </a-form-item>
    </a-form>
  </div>
</template>

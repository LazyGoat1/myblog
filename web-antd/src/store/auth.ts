import { defineStore } from 'pinia';
import { ref } from 'vue';
import { loginApi, getUserInfoApi } from '@/api/auth';
import { message } from 'ant-design-vue';
import type { LoginRequest, UserInfo } from '@/api/types';

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('accessToken') || '');
  const refreshToken = ref(localStorage.getItem('refreshToken') || '');
  const user = ref<UserInfo | null>(null);

  /** 登录 */
  async function login(params: LoginRequest) {
    const body = await loginApi(params);
    token.value = body.accessToken;
    refreshToken.value = body.refreshToken;
    localStorage.setItem('accessToken', body.accessToken);
    localStorage.setItem('refreshToken', body.refreshToken);
    user.value = body.user;
    message.success('登录成功');
    return body;
  }

  /** 获取用户信息 */
  async function fetchUser() {
    try { user.value = await getUserInfoApi(); } catch { /* ignore */ }
  }

  /** 登出 */
  function logout() {
    token.value = '';
    refreshToken.value = '';
    user.value = null;
    localStorage.clear();
  }

  return { token, refreshToken, user, login, fetchUser, logout };
});

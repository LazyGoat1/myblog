import axios from 'axios';
import { message } from 'ant-design-vue';

/** 后端统一响应格式 */
interface ApiResponse<T> { success: boolean; message: string; data: T; }

// 开发环境：走 vite proxy；生产/打包：直连后端服务器
const baseURL = import.meta.env.PROD ? 'http://218.244.155.112:5000' : '';
const instance = axios.create({ baseURL });

// 请求拦截：附加 Token
instance.interceptors.request.use((config) => {
  const token = localStorage.getItem('accessToken');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

// 响应拦截：解构 ApiResponse + 401 刷新
instance.interceptors.response.use(
  (res) => {
    const body = res.data as ApiResponse<unknown>;
    if (body && typeof body === 'object' && 'success' in body) {
      if (body.success) return { ...res, data: body.data };
      return Promise.reject(new Error(body.message || '请求失败'));
    }
    return res;
  },
  async (err) => {
    if (err.response?.status === 401) {
      const rtoken = localStorage.getItem('refreshToken');
      if (rtoken) {
        try {
          const r = await axios.post('/api/auth/refresh', { refreshToken: rtoken });
          const d = r.data as ApiResponse<{ accessToken: string; refreshToken: string }>;
          if (d.success) {
            localStorage.setItem('accessToken', d.data.accessToken);
            if (d.data.refreshToken) localStorage.setItem('refreshToken', d.data.refreshToken);
            err.config.headers.Authorization = `Bearer ${d.data.accessToken}`;
            return axios(err.config);
          }
        } catch { /* ignore */ }
      }
      localStorage.clear();
      window.location.href = '/#/login';
    }
    const msg = (err.response?.data as ApiResponse<unknown>)?.message || err.message || '网络错误';
    message.error(msg);
    return Promise.reject(err);
  },
);

/** 类型安全的 HTTP 客户端 — 拦截器解掉了 ApiResponse 包装，直接返回 T */
const http = {
  get<T>(url: string, config?: any) { return instance.get(url, config).then(r => r.data as T) as Promise<T>; },
  post<T>(url: string, data?: any, config?: any) { return instance.post(url, data, config).then(r => r.data as T) as Promise<T>; },
  put<T>(url: string, data?: any, config?: any) { return instance.put(url, data, config).then(r => r.data as T) as Promise<T>; },
  delete<T>(url: string, config?: any) { return instance.delete(url, config).then(r => r.data as T) as Promise<T>; },
};

export default http;

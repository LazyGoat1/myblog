import http from './request';
import type { LoginRequest, LoginResponse, UserInfo } from './types';

export function loginApi(data: LoginRequest) {
  return http.post<LoginResponse>('/api/auth/login', data);
}
export function getUserInfoApi() {
  return http.get<UserInfo>('/api/auth/profile');
}

import http from './request';
import type { AboutDto } from './types';
export type { AboutDto };

export function getAbout() { return http.get<AboutDto>('/api/about'); }
export function saveAbout(data: AboutDto) { return http.post('/api/admin/about', data); }

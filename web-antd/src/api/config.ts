import http from './request';
import type { SiteConfigDto } from './types';
export type { SiteConfigDto };

export function getSiteConfig() { return http.get<Record<string, string>>('/api/site/config/config'); }
export function getConfigByGroup(group: string) { return http.get<SiteConfigDto[]>(`/api/site/config/admin/config/${group}`); }
export function saveConfig(configs: SiteConfigDto[]) { return http.post('/api/site/config/admin/config', configs); }

import http from './request';
import type { SystemLogDto, LogQuery, PagedResult } from './types';
export type { SystemLogDto, LogQuery, PagedResult };

export function getLogs(params: LogQuery) { return http.get<PagedResult<SystemLogDto>>('/api/system/logs', { params }); }
export function cleanLogs(daysOld: number) { return http.delete<number>('/api/system/logs/clean', { params: { daysOld } }); }

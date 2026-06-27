import http from './request';
import type { TagDto, TagRequest } from './types';
export type { TagDto, TagRequest };

export function getTags() { return http.get<TagDto[]>('/api/tags'); }
export function createTag(data: TagRequest) { return http.post<TagDto>('/api/admin/tags', data); }
export function updateTag(id: string, data: TagRequest) { return http.put<TagDto>(`/api/admin/tags/${id}`, data); }
export function deleteTag(id: string) { return http.delete(`/api/admin/tags/${id}`); }

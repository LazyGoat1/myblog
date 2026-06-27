import http from './request';
import type { FriendLinkDto, FriendLinkRequest } from './types';
export type { FriendLinkDto, FriendLinkRequest };

export function getLinks() { return http.get<FriendLinkDto[]>('/api/links'); }
export function createLink(data: FriendLinkRequest) { return http.post<FriendLinkDto>('/api/admin/links', data); }
export function updateLink(id: string, data: FriendLinkRequest) { return http.put<FriendLinkDto>(`/api/admin/links/${id}`, data); }
export function deleteLink(id: string) { return http.delete(`/api/admin/links/${id}`); }

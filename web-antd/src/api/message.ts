import http from './request';
import type { MessageDto, MessageRequest } from './types';
export type { MessageDto, MessageRequest };

export function getMessages(page = 1, pageSize = 20) { return http.get<MessageDto[]>('/api/messages', { params: { page, pageSize } }); }
export function createMessage(data: MessageRequest) { return http.post<MessageDto>('/api/admin/messages', data); }
export function deleteMessage(id: string) { return http.delete(`/api/admin/messages/${id}`); }

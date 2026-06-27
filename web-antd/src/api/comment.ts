import http from './request';
import type { CommentDto } from './types';
export type { CommentDto };

export function getComments(articleId: string) { return http.get<CommentDto[]>('/api/comments', { params: { articleId } }); }
export function deleteComment(id: string) { return http.delete(`/api/admin/comments/${id}`); }

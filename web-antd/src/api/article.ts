import http from './request';
import type { ArticleDto, ArticleRequest, ArticleQuery, PagedResult } from './types';
export type { ArticleDto, ArticleRequest, ArticleQuery, PagedResult };

export function getArticles(params: ArticleQuery) { return http.get<PagedResult<ArticleDto>>('/api/articles', { params }); }
export function getArticle(id: string) { return http.get<ArticleDto>(`/api/articles/${id}`); } // 公开访问，会+1浏览量
export function getArticleAdmin(id: string) { return http.get<ArticleDto>(`/api/admin/articles/${id}`); } // 管理端，不+1
export function createArticle(data: ArticleRequest) { return http.post<ArticleDto>('/api/admin/articles', data); }
export function updateArticle(id: string, data: ArticleRequest) { return http.put<ArticleDto>(`/api/admin/articles/${id}`, data); }
export function deleteArticle(id: string) { return http.delete(`/api/admin/articles/${id}`); }
export function restoreArticle(id: string) { return http.post(`/api/admin/articles/${id}/restore`); }
export function permanentDeleteArticle(id: string) { return http.delete(`/api/admin/articles/${id}/permanent`); }
export function getTrashArticles(params: { page?: number; pageSize?: number }) { return http.get<PagedResult<ArticleDto>>('/api/admin/articles/trash', { params }); }

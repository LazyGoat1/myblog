import http from './request';
import type { CategoryDto, CategoryRequest } from './types';
export type { CategoryDto, CategoryRequest };

export function getCategories() { return http.get<CategoryDto[]>('/api/categories'); }
export function createCategory(data: CategoryRequest) { return http.post<CategoryDto>('/api/admin/categories', data); }
export function updateCategory(id: string, data: CategoryRequest) { return http.put<CategoryDto>(`/api/admin/categories/${id}`, data); }
export function deleteCategory(id: string) { return http.delete(`/api/admin/categories/${id}`); }

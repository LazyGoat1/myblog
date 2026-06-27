import type { Article, Category, Tag, AboutInfo, Comment, FriendLink, Message } from '../types'

const BASE_URL = '/api'

/** 后端统一响应: { success, message, data }，自动解包 data */
async function request<T>(url: string, options?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE_URL}${url}`, {
    headers: { 'Content-Type': 'application/json' },
    ...options,
  })
  if (!res.ok) {
    throw new Error(`API Error: ${res.status} — ${url}`)
  }
  const json = await res.json()
  // 解包 ApiResponse<T>
  if (json && typeof json === 'object' && 'success' in json) {
    if (json.success) return json.data as T
    throw new Error(json.message || '请求失败')
  }
  return json as T
}

// ── Articles ────────────────────────────────────────────────
interface PagedResult<T> { items: T[]; total: number; page: number; pageSize: number; totalPages: number }

export async function getArticles(params?: Record<string, string>): Promise<Article[]> {
  const qs = params ? '?' + new URLSearchParams(params).toString() : ''
  const res = await request<PagedResult<Article>>(`/articles${qs}`)
  return res?.items || (res as unknown as Article[])
}

/** 分页获取文章（置顶包含在列表内，后端自动排最前） */
export async function getArticlesPaged(page: number, pageSize: number): Promise<PagedResult<Article>> {
  return request<PagedResult<Article>>(`/articles?page=${page}&pageSize=${pageSize}`)
}

export function getArticleById(id: string): Promise<Article> {
  return request<Article>(`/articles/${id}`)
}

export function getArticleBySlug(slug: string): Promise<Article> {
  return request<Article>(`/articles/slug/${slug}`)
}

async function getArticleList(url: string): Promise<Article[]> {
  const res = await request<PagedResult<Article>>(url)
  return res?.items || (res as unknown as Article[])
}

export function getPinnedArticles(): Promise<Article[]> { return getArticleList('/articles?pinned=true') }
export function getFeaturedArticles(): Promise<Article[]> { return getArticleList('/articles?featured=true') }
export function getPopularArticles(): Promise<Article[]> { return getArticleList('/articles?sort=popular') }
export function getArticlesByCategory(categoryId: string): Promise<Article[]> { return getArticleList(`/articles?categoryId=${categoryId}`) }
export function getArticlesByTag(tagId: string): Promise<Article[]> { return getArticleList(`/articles?tagId=${tagId}`) }
export function searchArticles(query: string): Promise<Article[]> { return getArticleList(`/articles/search?q=${encodeURIComponent(query)}`) }

export function getPrevArticle(id: string): Promise<Article | null> {
  return request<Article | null>(`/articles/${id}/prev`)
}

export function getNextArticle(id: string): Promise<Article | null> {
  return request<Article | null>(`/articles/${id}/next`)
}

export function getRelatedArticles(id: string, limit = 4): Promise<Article[]> {
  return request<Article[]>(`/articles/${id}/related?limit=${limit}`)
}

export function likeArticle(id: string): Promise<void> {
  return request(`/articles/${id}/like`, { method: 'POST' })
}

export function getArchiveGroups(): Promise<{ year: number; months: { month: number; articles: Article[] }[] }[]> {
  return request('/articles/archive')
}

// ── Categories ──────────────────────────────────────────────
export function getCategories(): Promise<Category[]> {
  return request<Category[]>('/categories')
}

export function getCategoryById(id: string): Promise<Category> {
  return request<Category>(`/categories/${id}`)
}

export function getCategoryArticleCount(id: string): Promise<number> {
  return request<number>(`/categories/${id}/count`)
}

// ── Tags ────────────────────────────────────────────────────
export function getTags(): Promise<Tag[]> {
  return request<Tag[]>('/tags')
}

export function getTagById(id: string): Promise<Tag> {
  return request<Tag>(`/tags/${id}`)
}

export function getTagArticleCount(id: string): Promise<number> {
  return request<number>(`/tags/${id}/count`)
}

// ── Comments ────────────────────────────────────────────────
export function getComments(articleId: string): Promise<Comment[]> {
  return request<Comment[]>(`/comments?articleId=${articleId}`)
}

export function postComment(comment: Omit<Comment, 'id' | 'createdAt' | 'likes'>): Promise<Comment> {
  return request<Comment>('/comments', {
    method: 'POST',
    body: JSON.stringify(comment),
  })
}

// ── About ───────────────────────────────────────────────────
export function getAbout(): Promise<AboutInfo> {
  return request<AboutInfo>('/about')
}

// ── Links ───────────────────────────────────────────────────
export function getLinks(): Promise<FriendLink[]> {
  return request<FriendLink[]>('/links')
}

// ── Messages ────────────────────────────────────────────────
export function getMessages(): Promise<Message[]> {
  return request<Message[]>('/messages')
}

// ── Tarot ────────────────────────────────────────────────────
export function tarotStatus(): Promise<{ canDraw: boolean; todayReading: any }> {
  return request('/tarot/status')
}
export function tarotDraw(spread: string, cards: { id: string; reversed: boolean }[]) {
  return request('/tarot/draw', { method: 'POST', body: JSON.stringify({ spread, cards }) })
}
export function tarotHistory(page: number, pageSize: number) {
  return request(`/tarot/history?page=${page}&pageSize=${pageSize}`)
}
export function tarotDelete(id: string) {
  return request(`/tarot/history/${id}`, { method: 'DELETE' })
}

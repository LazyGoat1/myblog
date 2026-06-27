// ========================== 文章模块 请求/响应类型 ==========================

/** 文章 DTO */
export interface ArticleDto {
  id: string; title: string; slug: string; excerpt: string;
  content: string; contentHtml: string; cover?: string;
  categoryId: string; categoryName: string;
  tagIds: string[]; tagNames: string[];
  author: { name: string; avatar: string; bio: string; github: string; email: string };
  createdAt: string; updatedAt: string;
  views: number; likes: number; commentsCount: number;
  isPinned: boolean; isFeatured: boolean; isPopular: boolean;
}

/** 创建/更新文章请求 */
export interface ArticleRequest {
  title: string; excerpt: string; content: string; cover?: string;
  categoryId: string; tagIds: string[];
  isPinned: boolean; isFeatured: boolean; isPublished: boolean;
  keywords: string[];
}

/** 文章列表查询参数 */
export interface ArticleQuery {
  categoryId?: string; tagId?: string; search?: string;
  sort?: string; pinned?: boolean; featured?: boolean;
  page?: number; pageSize?: number;
}

/** 分页结果 */
export interface PagedResult<T> {
  items: T[]; total: number; page: number; pageSize: number; totalPages: number;
}

// ========================== 分类模块 请求/响应类型 ==========================

export interface CategoryDto { id: string; name: string; slug: string; description: string; articleCount: number; }
export interface CategoryRequest { name: string; description: string; }

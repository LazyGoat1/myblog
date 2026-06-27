// ========================== 评论模块 请求/响应类型 ==========================

export interface CommentDto { id: string; articleId: string; author: string; avatar: string; content: string; createdAt: string; likes: number; }

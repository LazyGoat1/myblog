// ========================== 碎碎念模块 请求/响应类型 ==========================

export interface MessageDto { id: string; content: string; createdAt: string; mood?: string; }
export interface MessageRequest { content: string; mood?: string; }

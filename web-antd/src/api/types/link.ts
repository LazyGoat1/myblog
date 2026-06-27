// ========================== 友链模块 请求/响应类型 ==========================

export interface FriendLinkDto { id: string; name: string; url: string; avatar: string; description: string; }
export interface FriendLinkRequest { name: string; url: string; avatar: string; description: string; }

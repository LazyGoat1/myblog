// ========================== 系统日志模块 请求/响应类型 ==========================

export interface SystemLogDto { id: string; level: string; message: string; logger: string; exception?: string; requestPath?: string; requestMethod?: string; userName?: string; ipAddress?: string; timestamp: string; }
export interface LogQuery { level?: string; startDate?: string; endDate?: string; page?: number; pageSize?: number; }

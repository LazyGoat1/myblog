// ========================== 关于模块 请求/响应类型 ==========================

export interface SkillItem { name: string; level: number; category: string; }
export interface TimelineItem { year: string; title: string; description: string; }
export interface AboutDto {
  name: string; avatar: string; title: string; bio: string; techStack: string[];
  github: string; email: string; website: string; location: string;
  skills: SkillItem[]; timeline: TimelineItem[];
}

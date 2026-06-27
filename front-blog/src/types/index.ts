export interface Article {
  id: string
  title: string
  slug: string
  excerpt: string
  content: string           // Markdown
  contentHtml: string        // 渲染后的 HTML
  cover?: string
  categoryId: string
  categoryName: string
  tagIds: string[]
  tagNames: string[]
  createdAt: string
  updatedAt: string
  views: number
  likes: number
  commentsCount: number
  isPinned: boolean
  isFeatured: boolean
  isPopular: boolean
}

export interface Category {
  id: string
  name: string
  slug: string
  description: string
  articleCount: number
}

export interface Tag {
  id: string
  name: string
  slug: string
  articleCount: number
}

export interface AboutInfo {
  name: string
  avatar: string
  title: string
  bio: string
  techStack: string[]
  github: string
  email: string
  website: string
  location: string
  skills: Skill[]
  timeline: TimelineItem[]
}

export interface Skill {
  name: string
  level: number
  category: string
}

export interface TimelineItem {
  year: string
  title: string
  description: string
}

export interface ArchiveGroup {
  year: number
  months: ArchiveMonth[]
}

export interface ArchiveMonth {
  month: number
  articles: Article[]
}

export interface Comment {
  id: string
  articleId: string
  author: string
  avatar: string
  content: string
  createdAt: string
  likes: number
}

export interface FriendLink {
  id: string
  name: string
  url: string
  avatar: string
  description: string
}

export interface Message {
  id: string
  content: string
  createdAt: string
  mood?: string
  images?: string[]
}

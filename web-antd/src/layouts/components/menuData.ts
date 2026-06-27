import {
  DashboardOutlined, FileTextOutlined, FolderOpenOutlined,
  TagsOutlined, SettingOutlined, ControlOutlined,
} from '@ant-design/icons-vue';
import type { Component } from 'vue';

export interface MenuItem {
  key: string;
  icon: Component;
  label: string;
  children?: { key: string; label: string }[];
}

export const menuItems: MenuItem[] = [
  { key: '/dashboard', icon: DashboardOutlined, label: '仪表盘' },
  {
    key: 'content', icon: FileTextOutlined, label: '内容管理',
    children: [
      { key: '/articles', label: '文章管理' },
      { key: '/comments', label: '评论管理' },
    ],
  },
  {
    key: 'taxonomy', icon: FolderOpenOutlined, label: '分类目录',
    children: [
      { key: '/categories', label: '分类管理' },
      { key: '/tags', label: '标签管理' },
      { key: '/links', label: '友链管理' },
    ],
  },
  {
    key: 'site', icon: SettingOutlined, label: '站点设置',
    children: [
      { key: '/about', label: '关于我' },
      { key: '/messages', label: '碎碎念' },
      { key: '/config', label: '站点配置' },
    ],
  },
  {
    key: 'system', icon: ControlOutlined, label: '系统管理',
    children: [
      { key: '/trash', label: '回收站' },
      { key: '/logs', label: '系统日志' },
    ],
  },
];

/** 子路径 → 父级组名映射（供面包屑用） */
export const MENU_GROUPS: Record<string, string> = {
  articles: '内容管理', comments: '内容管理',
  categories: '分类目录', tags: '分类目录', links: '分类目录',
  about: '站点设置', messages: '站点设置', config: '站点设置',
  trash: '系统管理', logs: '系统管理',
};

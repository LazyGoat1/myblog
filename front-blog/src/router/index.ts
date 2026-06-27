import { createRouter, createWebHashHistory } from 'vue-router'
import type { RouteRecordRaw } from 'vue-router'

const routes: RouteRecordRaw[] = [
  {
    path: '/',
    name: 'Home',
    component: () => import('../views/HomeView.vue'),
    meta: { title: '' },
  },
  {
    path: '/article/:id',
    name: 'ArticleDetail',
    component: () => import('../views/ArticleDetailView.vue'),
  },
  {
    path: '/categories',
    name: 'CategoryList',
    component: () => import('../views/CategoryListView.vue'),
    meta: { title: '分类' },
  },
  {
    path: '/category/:id',
    name: 'CategoryArticles',
    component: () => import('../views/CategoryArticlesView.vue'),
    meta: { title: '分类' },
  },
  {
    path: '/tags',
    name: 'TagList',
    component: () => import('../views/TagListView.vue'),
    meta: { title: '标签' },
  },
  {
    path: '/tag/:id',
    name: 'TagArticles',
    component: () => import('../views/TagArticlesView.vue'),
    meta: { title: '标签' },
  },
  {
    path: '/search',
    name: 'Search',
    component: () => import('../views/SearchView.vue'),
    meta: { title: '搜索' },
  },
  {
    path: '/about',
    name: 'About',
    component: () => import('../views/AboutView.vue'),
    meta: { title: '关于' },
  },
  {
    path: '/links',
    name: 'Links',
    component: () => import('../views/LinksView.vue'),
    meta: { title: '友链' },
  },
  {
    path: '/message',
    name: 'Message',
    component: () => import('../views/MessageView.vue'),
    meta: { title: '碎碎念' },
  },
  {
    path: '/tarot',
    name: 'Tarot',
    component: () => import('../views/TarotView.vue'),
    meta: { title: '塔罗' },
  },
  {
    path: '/archive',
    name: 'Archive',
    component: () => import('../views/ArchiveView.vue'),
    meta: { title: '归档' },
  },
  {
    path: '/popular',
    name: 'Popular',
    component: () => import('../views/PopularView.vue'),
    meta: { title: '热门' },
  },
  {
    path: '/:pathMatch(.*)*',
    name: 'NotFound',
    component: () => import('../views/NotFoundView.vue'),
    meta: { hideSidebar: true },
  },
]

const router = createRouter({
  history: createWebHashHistory(),
  routes,
  scrollBehavior(to, _from, savedPosition) {
    if (savedPosition) return savedPosition
    if (to.hash) return { el: to.hash, behavior: 'smooth' }
    return { top: 0 }
  },
})

/** 根据路由 meta 动态设置网页标题 */
router.afterEach((to) => {
  const siteName = '小赵同学的技术博客'
  const title = (to.meta?.title as string) || ''
  document.title = title ? `${title} - ${siteName}` : siteName
})

export default router

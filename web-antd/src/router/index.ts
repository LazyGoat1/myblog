import { createRouter, createWebHashHistory } from 'vue-router';

const routes = [
  { path: '/login', name: 'Login', component: () => import('@/views/login/index.vue') },
  {
    path: '/',
    component: () => import('@/layouts/AdminLayout.vue'),
    redirect: '/dashboard',
    children: [
      { path: 'dashboard', name: 'Dashboard', component: () => import('@/views/dashboard/index.vue'), meta: { title: '仪表盘' } },
      { path: 'articles', name: 'Articles', component: () => import('@/views/articles/index.vue'), meta: { title: '文章管理' } },
      { path: 'articles/create', name: 'ArticleCreate', component: () => import('@/views/articles/edit.vue'), meta: { title: '写文章' } },
      { path: 'articles/:id/edit', name: 'ArticleEdit', component: () => import('@/views/articles/edit.vue'), meta: { title: '编辑文章' } },
      { path: 'trash', name: 'Trash', component: () => import('@/views/articles/trash.vue'), meta: { title: '回收站' } },
      { path: 'categories', name: 'Categories', component: () => import('@/views/categories/index.vue'), meta: { title: '分类管理' } },
      { path: 'tags', name: 'Tags', component: () => import('@/views/tags/index.vue'), meta: { title: '标签管理' } },
      { path: 'comments', name: 'Comments', component: () => import('@/views/comments/index.vue'), meta: { title: '评论管理' } },
      { path: 'links', name: 'Links', component: () => import('@/views/links/index.vue'), meta: { title: '友链管理' } },
      { path: 'about', name: 'About', component: () => import('@/views/about/index.vue'), meta: { title: '关于我' } },
      { path: 'messages', name: 'Messages', component: () => import('@/views/messages/index.vue'), meta: { title: '碎碎念' } },
      { path: 'config', name: 'Config', component: () => import('@/views/config/index.vue'), meta: { title: '站点配置' } },
      { path: 'logs', name: 'Logs', component: () => import('@/views/logs/index.vue'), meta: { title: '系统日志' } },
      { path: 'change-password', name: 'ChangePassword', component: () => import('@/views/login/ChangePasswordModal.vue'), meta: { title: '修改密码' } },
    ],
  },
];

const router = createRouter({ history: createWebHashHistory(), routes });

router.beforeEach((to, _from, next) => {
  const token = localStorage.getItem('accessToken');
  if (to.path !== '/login' && !token) return next('/login');
  if (to.path === '/login' && token) return next('/dashboard');
  next();
});

export default router;

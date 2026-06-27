import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';
import { fileURLToPath, URL } from 'node:url';

export default defineConfig({
  plugins: [vue()],
  resolve: { alias: { '@': fileURLToPath(new URL('./src', import.meta.url)) } },
  server: {
    port: 5666,
    proxy: {
      '/api': {
        target: 'http://218.244.155.112:5000',
        changeOrigin: true,
      },
    },
  },
});

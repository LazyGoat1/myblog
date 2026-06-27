import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  server: {
    open: true,
    port: 5173,
    proxy: {
      '/api': {
        target: 'https://localhost:7093',
        changeOrigin: true,
        secure: false,
      },
    },
  },
})

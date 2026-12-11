import { defineConfig } from 'vite'; import vue from '@vitejs/plugin-vue'
export default defineConfig({
  plugins: [vue()],
  server: { proxy: { '/api': { target: process.env.QFC_ADMIN_API_TARGET ?? 'https://admin.queimadosfutebolclube.com.br', changeOrigin: true, secure: true } } }
})

import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import { fileURLToPath, URL } from 'node:url'

export default defineConfig({
  plugins: [vue()],
  resolve: { alias: { '@': fileURLToPath(new URL('./src', import.meta.url)) } },
  server: {
    port: 5173,
    // Proxy: el navegador cree que frontend y API son el mismo origen
    proxy: {
      '/api': { target: 'http://localhost:5080', changeOrigin: true }
    }
  }
})

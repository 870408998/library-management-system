import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  base: '/m/',
  plugins: [vue()],
  server: {
    proxy: {
      '/api': 'http://localhost:5137'
    }
  },
  test: {
    environment: 'jsdom'
  }
})

import { defineConfig, loadEnv } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '')
  const backendUrl = env.VITE_BACKEND_URL || 'http://localhost:5077'
  const port = Number(env.VITE_PORT) || 5173

  return {
    plugins: [react(), tailwindcss()],
    server: {
      port,
      proxy: {
        '/api': { target: backendUrl, changeOrigin: true },
        '/hubs': { target: backendUrl, changeOrigin: true, ws: true },
      },
    },
  }
})

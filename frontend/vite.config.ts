import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// 通しテストでは、開発用とは別の API につなぐ
const target = process.env.API_URL ?? 'http://localhost:5080'
const API = ['/categories', '/equipment', '/loans', '/members', '/overview', '/repairs', '/reservations']

export default defineConfig({
  plugins: [react()],
  resolve: { tsconfigPaths: true },
  server: { proxy: Object.fromEntries(API.map((path) => [path, target])) },
})

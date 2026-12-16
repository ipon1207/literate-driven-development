import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

const API = ['/categories', '/equipment', '/loans', '/members', '/overview', '/repairs', '/reservations']

export default defineConfig({
  plugins: [react()],
  resolve: { tsconfigPaths: true },
  server: { proxy: Object.fromEntries(API.map((path) => [path, 'http://localhost:5080'])) },
})

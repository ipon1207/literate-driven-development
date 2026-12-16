import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react()],
  server: { proxy: { '/loans': 'http://localhost:5080', '/equipment': 'http://localhost:5080' } },
})

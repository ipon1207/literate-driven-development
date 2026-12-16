import react from '@vitejs/plugin-react'
import { configDefaults, defineConfig } from 'vitest/config'

// 通しテストでは、開発用とは別の API につなぐ
const target = process.env.API_URL ?? 'http://localhost:5080'
const API = ['/categories', '/equipment', '/loans', '/members', '/overview', '/repairs', '/reservations']

export default defineConfig({
  plugins: [react()],
  resolve: { tsconfigPaths: true },
  // ミューテーションテストが失敗すると、壊したコードの複製が残ることがある
  test: { exclude: [...configDefaults.exclude, '.stryker-tmp/**'] },
  server: { proxy: Object.fromEntries(API.map((path) => [path, target])) },
})

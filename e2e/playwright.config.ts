import { defineConfig } from '@playwright/test'

export default defineConfig({
  testDir: 'app',
  // 同じ DB を使うので、テストごとに別の名前の備品と利用者を作る
  fullyParallel: true,
  forbidOnly: !!process.env.CI,
  use: { baseURL: 'http://localhost:5174', trace: 'retain-on-failure' },
  webServer: {
    command: 'node stack.ts',
    url: 'http://localhost:5174/overview',
    timeout: 180_000,
    gracefulShutdown: { signal: 'SIGTERM', timeout: 15_000 },
  },
})

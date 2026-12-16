import { defineConfig } from '@playwright/test'

const base = `${process.env.DOCS_BASE ?? ''}/`

export default defineConfig({
  testDir: 'docs',
  fullyParallel: true,
  forbidOnly: !!process.env.CI,
  use: { baseURL: `http://localhost:4174${base}`, trace: 'retain-on-failure' },
  webServer: { command: 'npx vitepress preview --port 4174', cwd: '../docs', url: `http://localhost:4174${base}` },
})

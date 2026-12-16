import { readdirSync, readFileSync } from 'node:fs'
import { join } from 'node:path'
import { expect, test } from '@playwright/test'

// 図はブラウザで描くので、書式の誤りはサイトの生成では見つからない
const dist = join(import.meta.dirname, '../../docs/.vitepress/dist')
const pages = readdirSync(dist, { recursive: true, encoding: 'utf8' }).filter(
  (path) => path.endsWith('.html') && readFileSync(join(dist, path), 'utf8').includes('class="mermaid-diagram"'),
)

test('図のあるページが見つかる', () => {
  expect(pages).toContain('architecture.html')
  expect(pages).toContain('database.html')
})

for (const path of pages) {
  test(`${path} の図がすべて描かれる`, async ({ page }) => {
    const errors: string[] = []
    page.on('pageerror', (error) => errors.push(error.message))
    await page.goto(path)
    const diagrams = page.locator('.mermaid-diagram')
    const count = await diagrams.count()
    await expect(diagrams.locator('> svg')).toHaveCount(count, { timeout: 20_000 })
    expect(errors).toEqual([])
  })
}

test('図が後から入っても、開いた見出しが画面に残る', async ({ page }) => {
  await page.goto('features/loans#extendloan')
  const diagrams = page.locator('.mermaid-diagram')
  await expect(diagrams.locator('> svg')).toHaveCount(await diagrams.count(), { timeout: 20_000 })
  await expect(page.locator('#extendloan')).toBeInViewport()
})

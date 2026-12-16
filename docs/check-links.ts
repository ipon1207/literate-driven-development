/**
 * 生成したサイトの中のリンクが、実在するページと見出しを指しているかを調べる。
 *
 * VitePress はページの有無しか調べないので、`/database#loans` のような見出しの間違いを見逃す。
 */
import { existsSync, readdirSync, readFileSync } from 'node:fs'
import { join } from 'node:path'

const dist = join(import.meta.dirname, '.vitepress/dist')
const base = `${process.env.DOCS_BASE ?? ''}/`
const site = 'http://site'

const pages = new Map(
  readdirSync(dist, { recursive: true, encoding: 'utf8' })
    // ほかのツールが丸ごと作ったページは、こちらでは直せない
    .filter((path) => path.endsWith('.html') && !/^(storybook|scalar)\//.test(path))
    .map((path) => [path, readFileSync(join(dist, path), 'utf8')]),
)
const ids = new Map([...pages].map(([path, html]) => [path, new Set(matches(html, /\sid="([^"]+)"/g))]))

const broken = new Set<string>()
let count = 0
for (const [path, html] of pages) {
  for (const href of matches(html, /<a [^>]*href="([^"]+)"/g)) {
    const url = new URL(href, `${site}${base}${path}`)
    if (url.origin !== site) continue
    count++
    const target = decodeURIComponent(url.pathname).replace(base, '')
    const file = [target, `${target}.html`, join(target, 'index.html')].find((name) => /\.\w+$/.test(name) && existsSync(join(dist, name)))
    const anchor = decodeURIComponent(url.hash.slice(1))
    if (!file || (anchor && ids.has(file) && !ids.get(file)!.has(anchor))) broken.add(`${href}（${path}）`)
  }
}
if (broken.size) {
  throw new Error(`リンク切れが${broken.size}件あります。\n${[...broken].slice(0, 20).map((link) => `  ${link}`).join('\n')}`)
}
console.log(`${pages.size}ページ、${count}件のリンクに切れはありません。`)

function matches(html: string, pattern: RegExp) {
  return [...html.matchAll(pattern)].map((match) => match[1]!.replaceAll('&amp;', '&').replaceAll('&quot;', '"'))
}

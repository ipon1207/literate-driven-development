/** C# のコメントを、コンパイラの XML から取り出して Markdown にする。 */
import { readdir, readFile } from 'node:fs/promises'
import { join } from 'node:path'
import { mermaid } from './markdown.ts'
import { backend, csharp } from './paths.ts'

export const comments = await readCompilerComments()
/** DocFx が作ったページの一覧。 */
export const pages = new Set((await readdir(csharp)).filter((file) => file.endsWith('.md') && file !== 'Program.md'))

/** 全プロジェクトのコンパイラの XML をつなげて返す。1つのプロジェクトに名前空間がいくつあってもよい。 */
async function readCompilerComments() {
  const projects = (await readdir(backend, { withFileTypes: true })).filter((entry) => entry.isDirectory())
  const files = projects.map(({ name }) =>
    readFile(join(backend, name, `bin/Debug/net10.0/${name}.xml`), 'utf8'),
  )
  return (await Promise.all(files)).join('\n')
}

/** 名前空間の題名と説明。書かれていなければ生成を止める。 */
export function readNamespaceDoc(namespace: string, base?: string) {
  const id = `T:${namespace}.NamespaceDoc`
  const summary = findComment(id, 'summary')
  if (!summary) throw new Error(`${namespace} に NamespaceDoc がありません。名前空間の説明を書いてください。`)
  return {
    title: renderComment(summary).replace(/。$/, ''),
    body: renderComment(findComment(id, 'remarks') ?? '', base),
  }
}

/** 操作の題名と説明。OpenAPI に載るコメントと同じ物を使う。 */
export function readOperationDoc(endpoint: string, base?: string) {
  const id = comments.match(new RegExp(`<member name="(M:${endpoint.replaceAll('.', '\\.')}\\.Handle\\([^"]*)">`))?.[1]
  const summary = id && findComment(id, 'summary')
  if (!summary) throw new Error(`${endpoint} の Handle に説明（summary）がありません。`)
  return { title: renderComment(summary), body: renderComment(findComment(id, 'remarks') ?? '', base) }
}

/** XML コメントを識別子で探す。`tag` を渡すと、その要素の中身だけを返す。 */
export function findComment(id: string, tag?: 'summary' | 'remarks') {
  const start = comments.indexOf(`<member name="${id}">`)
  if (start < 0) return undefined
  const body = comments.slice(comments.indexOf('>', start) + 1, comments.indexOf('</member>', start))
  return tag ? body.match(new RegExp(`<${tag}>([\\s\\S]*?)</${tag}>`))?.[1] : body
}

export function renderComment(body: string, base?: string) {
  return body
    .replace(/<code class="lang-mermaid">([\s\S]*?)<\/code>/g, (_, code: string) =>
      mermaid([unescapeHtml(code).trim()]),
    )
    .replace(/<see cref="\w:([^"]+)"\s*\/>/g, (_, uid: string) => linkTo(uid, base))
    .replace(/<see langword="([^"]+)"\s*\/>/g, '`$1`')
    .replace(/<\/?c>/g, '`')
    .replace(/<\/?(summary|remarks|para)>/g, '\n\n')
    .replace(/^[ \t]+/gm, '')
    .replace(/\n{3,}/g, '\n\n')
    .trim()
}

/** `Loan.Extend` のような短い名前から、コンパイラの XML での正式な識別子を探す。 */
export function resolveName(name: string) {
  const kind = name.includes('.') ? '[MPF]' : 'T'
  const pattern = new RegExp(`<member name="(${kind}:(?:\\w+\\.)*${name.replaceAll('.', '\\.')}(?:\\([^"]*)?)">`, 'g')
  const ids = [...comments.matchAll(pattern)].map((match) => match[1]!)
  if (ids.length !== 1) throw new Error(`${name} に当たる説明が${ids.length}件見つかりました。1件に決まる必要があります。`)
  return ids[0]!
}

/** `Lending.Domain.Loan.StatusOn(System.DateOnly)` のような識別子を、ページ内の位置へのリンクにする。 */
export function linkTo(uid: string, base = './', text?: string) {
  const path = uid.replace(/\(.*$/, '')
  const label = text ?? path.split('.').at(-1)
  const anchor = uid.replace(/[^A-Za-z0-9]/g, '_')
  const owner = path.slice(0, path.lastIndexOf('.'))
  if (pages.has(`${path}.md`)) return `<a href="${base}${path}.html">${label}</a>`
  if (pages.has(`${owner}.md`)) return `<a href="${base}${owner}.html#${anchor}">${label}</a>`
  return `<code>${label}</code>`
}

export function unescapeHtml(html: string) {
  return html
    .replaceAll('&lt;', '<')
    .replaceAll('&gt;', '>')
    .replaceAll('&quot;', '"')
    .replaceAll('&#39;', "'")
    .replaceAll('&amp;', '&')
}

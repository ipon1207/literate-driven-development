/** DocFx の Markdown を、VitePress が読める形に直し、名前空間の階層どおりのメニューを作る。 */
import { readFile, rm, writeFile } from 'node:fs/promises'
import { join } from 'node:path'
import { parse } from 'yaml'
import { linkTo, pages, readNamespaceDoc, readOperationDoc, unescapeHtml } from './comments.ts'
import { writeJson } from './markdown.ts'
import { csharp } from './paths.ts'

interface TocItem {
  name: string
  href?: string
  items?: TocItem[]
}

interface MenuItem {
  text: string
  link?: string
  collapsed?: boolean
  items?: MenuItem[]
}

/** DocFx の英語見出しの言い換え。 */
const HEADINGS: Record<string, string> = {
  Classes: 'クラス',
  Enums: '列挙型',
  Fields: '値',
  Constructors: 'コンストラクター',
  Properties: 'プロパティ',
  Methods: 'メソッド',
  Remarks: '背景と理由',
  Examples: '使用例',
  Parameters: '引数',
  Returns: '戻り値',
  Exceptions: '例外',
  'Property Value': '型',
  'Field Value': '型',
}

export async function weaveCSharp() {
  // トップレベル文の入れ物で、読む価値のある説明がない
  await rm(join(csharp, 'Program.md'), { force: true })
  const toc = (parse(await readFile(join(csharp, 'toc.yml'), 'utf8')) as TocItem[]).filter(
    (item) => item.name !== 'Program',
  )
  for (const page of pages) {
    const path = join(csharp, page)
    const namespace = toc.find((item) => item.href === page)
    const text = arrange(fixMarkup(await readFile(path, 'utf8')))
    await writeFile(path, namespace ? insertIntro(text, introduce(namespace)) : text)
  }
  await writeJson('csharp/sidebar.json', buildMenu(toc))
}

/** 操作のフォルダーは、入口のコメントを説明として使う。フォルダーごとに同じ説明を書かせないため。 */
function introduce(namespace: TocItem) {
  const endpoint = namespace.items?.find((item) => namespace.name.endsWith(`.${item.name.replace(/Endpoint$/, '')}`))
  const { title, body } = endpoint
    ? readOperationDoc(`${namespace.name}.${endpoint.name}`)
    : readNamespaceDoc(namespace.name)
  return `${title}。\n\n${body}`
}

/** `Lending.Api.Features.Loans` のような名前を、フォルダーと同じ入れ子のメニューにする。 */
function buildMenu(toc: TocItem[]) {
  const roots: MenuItem[] = []
  for (const { name, href, items = [] } of toc) {
    const [product, project, ...folders] = name.split('.')
    let siblings = roots
    let node: MenuItem | undefined
    for (const text of [`${product}.${project}`, ...folders]) {
      node = siblings.find((item) => item.text === text)
      if (!node) {
        node = { text, collapsed: true, items: [] }
        siblings.push(node)
      }
      siblings = node.items!
    }
    node!.link = toLink(href)
    const types = items.filter((item) => item.href)
    siblings.push(...types.map((item) => ({ text: item.name, link: toLink(item.href) })))
  }
  // 業務ルールを先に読んでもらう
  return roots.sort((a, b) => Number(b.text.endsWith('.Domain')) - Number(a.text.endsWith('.Domain')))
}

function toLink(href = '') {
  return `/csharp/${href.replace(/\.md$/, '')}`
}

/** 理由を使用例より先に置き、読み手の役に立たない継承の一覧を省き、見出しを日本語にする。 */
function arrange(text: string) {
  return text
    .replace(/^#### (Inheritance|Implements|Inherited Members)\n[\s\S]*?(?=^#|(?![\s\S]))/gm, '')
    .replace(/(^## Examples\n[\s\S]*?)(^## Remarks\n[\s\S]*?)(?=^## |(?![\s\S]))/m, '$2$1')
    .replace(/^(#{2,4}) (.+?) *$/gm, (line, level, title) =>
      HEADINGS[title] ? `${level} ${HEADINGS[title]}` : line,
    )
}

/** 未解決の参照をリンクに、HTML のコードをコードブロックに直す。 */
function fixMarkup(text: string) {
  return text
    .replace(/<xref href="([^"]+)"[^>]*><\/xref>/g, (_, uid: string) =>
      linkTo(decodeURIComponent(uid)),
    )
    .replace(/<pre><code class="lang-(\w+)">([\s\S]*?)<\/code><\/pre>/g, (_, lang, body) => {
      const code = unescapeHtml(body)
      // DocFx は lang-mermaid の指定を csharp に置き換えるので、中身で見分ける
      const isMermaid = /^\s*(stateDiagram|flowchart|sequenceDiagram|classDiagram|erDiagram)/.test(code)
      return `\n\`\`\`${isMermaid ? 'mermaid' : lang === 'cs' ? 'csharp' : lang}\n${code}\n\`\`\`\n`
    })
}

/** 見出しのすぐ下に導入文を差し込む。 */
function insertIntro(text: string, intro: string) {
  return text.replace(/^(# .*)$/m, (heading) => `${heading}\n\n${intro}`)
}

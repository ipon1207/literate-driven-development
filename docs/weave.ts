/**
 * 各ツールの出力を、VitePress の1つのサイトに編み上げる。
 *
 * ここに置くのは変換とページの並びだけ。製品の説明は書かない。
 * 説明を直したくなったら、C# か TypeScript のコメントを直す。
 */
import { copyFile, mkdir, readdir, readFile, rm, writeFile } from 'node:fs/promises'
import { createRequire } from 'node:module'
import { basename, join } from 'node:path'
import { parse } from 'yaml'

const generated = join(import.meta.dirname, '.generated')
const csharp = join(generated, 'csharp')
const backend = join(import.meta.dirname, '../backend/src')
const frontend = join(import.meta.dirname, '../frontend/src')
const stories = join(import.meta.dirname, '../backend/tests/Lending.Stories')

interface TocItem {
  name: string
  href?: string
  items?: TocItem[]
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

/** 1枚の ER 図に載せるテーブルの上限。超えると線が追えなくなる。 */
const MAX_TABLES_PER_DIAGRAM = 12

const comments = await readCompilerComments()
const pages = await listCSharpPages()

await weaveCSharp()
await weaveArchitecture()
await weaveDatabase()
await weaveStories()
await weaveScalar()
await weavePortal()

/** DocFx の Markdown を、VitePress が読める形に直す。 */
async function weaveCSharp() {
  const toc = (parse(await readFile(join(csharp, 'toc.yml'), 'utf8')) as TocItem[])
    // トップレベル文の入れ物で、読む価値のある説明がない
    .filter((item) => item.name !== 'Program')
    // 業務ルールを先に読んでもらう
    .sort((a, b) => Number(isDomain(b.name)) - Number(isDomain(a.name)))

  for (const page of pages) {
    const path = join(csharp, page)
    const namespace = toc.find((item) => item.href === page)
    let text = arrange(fixMarkup(await readFile(path, 'utf8')))
    if (namespace) text = insertIntro(text, readNamespaceDoc(namespace.name))
    await writeFile(path, text)
  }

  const sidebar = toc.map((namespace) => ({
    text: namespace.name,
    link: toLink(namespace.href),
    // 名前空間が増えても一覧できるよう畳む。開いているページの分は自動で展開される
    collapsed: true,
    items: (namespace.items ?? [])
      .filter((item) => item.href)
      .map((item) => ({ text: item.name, link: toLink(item.href) })),
  }))
  await writeFile(join(csharp, 'sidebar.json'), JSON.stringify(sidebar, null, 2))
}

function isDomain(namespace: string) {
  return namespace.split('.').includes('Domain')
}

/** DocFx が作ったページの一覧。トップレベル文の入れ物は、読む価値がないので消す。 */
async function listCSharpPages() {
  await rm(join(csharp, 'Program.md'), { force: true })
  return new Set((await readdir(csharp)).filter((file) => file.endsWith('.md')))
}

/** 全プロジェクトのコンパイラの XML をつなげて返す。1つのプロジェクトに名前空間がいくつあってもよい。 */
async function readCompilerComments() {
  const projects = (await readdir(backend, { withFileTypes: true })).filter((entry) => entry.isDirectory())
  const files = projects.map(({ name }) =>
    readFile(join(backend, name, `bin/Debug/net10.0/${name}.xml`), 'utf8'),
  )
  return (await Promise.all(files)).join('\n')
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

/** `Lending.Domain.Loan.StatusOn(System.DateOnly)` のような識別子を、ページ内の位置へのリンクにする。 */
function linkTo(uid: string, base = './', text?: string) {
  const path = uid.replace(/\(.*$/, '')
  const label = text ?? path.split('.').at(-1)
  const anchor = uid.replace(/[^A-Za-z0-9]/g, '_')
  const owner = path.slice(0, path.lastIndexOf('.'))
  if (pages.has(`${path}.md`)) return `<a href="${base}${path}.html">${label}</a>`
  if (pages.has(`${owner}.md`)) return `<a href="${base}${owner}.html#${anchor}">${label}</a>`
  return `<code>${label}</code>`
}

function unescapeHtml(html: string) {
  return html
    .replaceAll('&lt;', '<')
    .replaceAll('&gt;', '>')
    .replaceAll('&quot;', '"')
    .replaceAll('&#39;', "'")
    .replaceAll('&amp;', '&')
}

/** DocFx の Markdown 出力が載せない名前空間の説明を、コンパイラの XML から取り出す。 */
function readNamespaceDoc(namespace: string, base?: string) {
  const body = findComment(`T:${namespace}.NamespaceDoc`)
  if (!body) throw new Error(`${namespace} に NamespaceDoc がありません。名前空間の説明を書いてください。`)
  return renderComment(body, base)
}

/** XML コメントを識別子で探す。`tag` を渡すと、その要素の中身だけを返す。 */
function findComment(id: string, tag?: 'summary' | 'remarks') {
  const start = comments.indexOf(`<member name="${id}">`)
  if (start < 0) return undefined
  const body = comments.slice(comments.indexOf('>', start) + 1, comments.indexOf('</member>', start))
  return tag ? body.match(new RegExp(`<${tag}>([\\s\\S]*?)</${tag}>`))?.[1] : body
}

function renderComment(body: string, base?: string) {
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

/** 見出しのすぐ下に導入文を差し込む。 */
function insertIntro(text: string, intro: string) {
  return text.replace(/^(# .*)$/m, (heading) => `${heading}\n\n${intro}`)
}

/** プロジェクト間の参照から、依存関係の図を作る。参照の設定そのものが原本になる。 */
async function weaveArchitecture() {
  const entries = await readdir(backend, { withFileTypes: true })
  const projects = await Promise.all(
    entries
      .filter((entry) => entry.isDirectory())
      .map(async ({ name }) => {
        const project = await readFile(join(backend, name, `${name}.csproj`), 'utf8')
        const references = [...project.matchAll(/<ProjectReference Include="[^"]*?([^/\\"]+)\.csproj"/g)]
        return { name, references: references.map((match) => match[1]!) }
      }),
  )
  const arrows = projects.flatMap(({ name, references }) =>
    references.map((reference) => `  ${name} --> ${reference}`),
  )
  const sections = projects
    .sort((a, b) => Number(isDomain(b.name)) - Number(isDomain(a.name)))
    .map(({ name }) => `## [${name}](./csharp/${name})\n\n${readNamespaceDoc(name, './csharp/')}`)
  await writePage('architecture', '全体の構造', [
    '矢印は「使う側」から「使われる側」に向かう。プロジェクト間の直接の参照だけを示す。',
    mermaid(['flowchart LR', ...projects.map(({ name }) => `  ${name}[${name}]`), ...arrows]),
    ...sections,
  ])
}

interface Table {
  name: string
  type: string
  group: string
  columns: {
    name: string
    property: string
    type: string
    nullable: boolean
    isPrimaryKey: boolean
    isForeignKey: boolean
    isUnique: boolean
  }[]
  foreignKeys: { parent: string; isRequired: boolean; isUnique: boolean; verb: string }[]
  indexes: { name: string; columns: string[]; isUnique: boolean; filter: string | null }[]
}

/** EF Core のモデルから、ER 図とテーブルの説明を作る。図は業務のまとまり（名前空間）ごとに分ける。 */
async function weaveDatabase() {
  const tables: Table[] = JSON.parse(await readFile(join(generated, 'model/schema.json'), 'utf8'))
  const groups = Map.groupBy(tables, (table) => table.group)
  const sections = [...groups].flatMap(([group, members]) => [
    `## ${group}`,
    drawEr(group, members),
    ...members.map(describeTable),
  ])
  await writePage('database', 'データベース', [
    '線の端の記号は件数を表す。縦棒は1、丸は0、三つまたは複数を指す。',
    ...sections,
  ])
}

function drawEr(group: string, members: Table[]) {
  const own = new Set(members.map((table) => table.name))
  // ほかのまとまりにあるテーブルも、線のつなぎ先として名前だけ載せる
  const outside = new Set(members.flatMap((t) => t.foreignKeys.map((k) => k.parent)).filter((n) => !own.has(n)))
  if (own.size + outside.size > MAX_TABLES_PER_DIAGRAM)
    throw new Error(`${group} の ER 図が${MAX_TABLES_PER_DIAGRAM}テーブルを超えます。名前空間を業務のまとまりで分けてください。`)
  return mermaid([
    'erDiagram',
    '  direction LR',
    ...members.flatMap((table) => [
      `  ${table.name} {`,
      ...table.columns.map((column) => {
        const keys = [column.isPrimaryKey && 'PK', column.isForeignKey && 'FK', column.isUnique && 'UK']
        return `    ${shortType(column.type)} ${column.name} ${keys.filter(Boolean).join(', ')}`.trimEnd()
      }),
      '  }',
    ]),
    ...members.flatMap((table) =>
      table.foreignKeys.map(
        (key) =>
          `  ${key.parent} ${key.isRequired ? '||' : '|o'}--${key.isUnique ? 'o|' : 'o{'} ${table.name} : "${key.verb}"`,
      ),
    ),
  ])
}

function describeTable(table: Table) {
  const entity = table.type.split('.').at(-1)
  const reason = [...comments.matchAll(/<member name="(T:[^"]+)">/g)]
    .map((match) => match[1]!)
    .find((id) => id.endsWith(`.${entity}Configuration`))
  const remarks = reason && findComment(reason, 'remarks')
  const rows = table.columns.map((column) => {
    const summary = findComment(`P:${table.type}.${column.property}`, 'summary')
    const text = summary ? renderComment(summary, './csharp/').replace(/\s*\n\s*/g, ' ') : ''
    return `| \`${column.name}\` | ${shortType(column.type)} | ${column.nullable ? '可' : ''} | ${text} |`
  })
  const indexes = table.indexes.map(
    (index) =>
      `- \`${index.name}\`: ${index.columns.join(', ')}${index.isUnique ? ' は一意' : ''}${index.filter ? `（\`${index.filter}\` の行だけ）` : ''}`,
  )
  return [
    `### ${table.name}`,
    renderComment(findComment(`T:${table.type}`, 'summary') ?? '', './csharp/'),
    ...(remarks ? [renderComment(remarks, './csharp/')] : []),
    ['| 列 | 型 | 空 | 説明 |', '| --- | --- | --- | --- |', ...rows].join('\n'),
    ...(indexes.length ? ['インデックス:', indexes.join('\n')] : []),
  ].join('\n\n')
}

/** PostgreSQL の長い型名を、図の中で空白を含まない通称に直す。 */
function shortType(type: string) {
  return type
    .replace('character varying', 'varchar')
    .replace('timestamp with time zone', 'timestamptz')
    .replaceAll(' ', '_')
}

function mermaid(lines: string[]) {
  return `\`\`\`mermaid\n${lines.join('\n')}\n\`\`\``
}

function writePage(name: string, title: string, sections: string[]) {
  return writeFile(join(generated, `${name}.md`), [`# ${title}`, ...sections].join('\n\n') + '\n')
}

/** テストとして書かれた読み物を、ページにする。 */
async function weaveStories() {
  await mkdir(join(generated, 'stories'), { recursive: true })
  const sources = await listSources()
  const index: { text: string; link: string }[] = []
  for (const file of (await readdir(stories)).filter((name) => name.endsWith('Story.cs')).sort()) {
    const source = await readFile(join(stories, file), 'utf8')
    const title = source.match(/<summary>(.+?)<\/summary>/)?.[1]
    if (!title) throw new Error(`${file} に題名（summary）がありません。`)
    const name = file
      .replace('Story.cs', '')
      .replace(/(?<!^)([A-Z])/g, '-$1')
      .toLowerCase()
    await writePage(`stories/${name}`, title, await tellStory(findRegion(source, 'Story', file), sources))
    index.push({ text: title, link: `/stories/${name}` })
  }
  await writeFile(join(generated, 'stories/index.json'), JSON.stringify(index, null, 2))
}

/** 行コメントを本文に、残りをコードブロックにする。 */
async function tellStory(story: string, sources: string[]) {
  const blocks: { prose: boolean; lines: string[] }[] = []
  for (const line of story.split('\n')) {
    const comment = line.match(/^\/\/ ?(.*)$/)
    const last = blocks.at(-1)
    if (!comment && !line.trim() && last?.prose) {
      last.lines.push('')
    } else if (last?.prose === !!comment) {
      last.lines.push(comment?.[1] ?? line)
    } else {
      blocks.push({ prose: !!comment, lines: [comment?.[1] ?? line] })
    }
  }
  const sections = blocks.map(async ({ prose, lines }) => {
    if (!prose) return `\`\`\`csharp\n${lines.join('\n').trim()}\n\`\`\``
    const told = lines.map(async (line) => {
      const [, directive, target = ''] = line.match(/^(引用|理由): (.+)$/) ?? []
      if (directive === '引用') return quoteCode(target, sources)
      if (directive === '理由') return quoteReason(target)
      return linkNames(line)
    })
    return (await Promise.all(told)).join('\n').trim()
  })
  return Promise.all(sections)
}

/** `Loan.cs#Extend` の形で指されたメソッドか region を、実装のファイルから抜き出す。 */
async function quoteCode(target: string, sources: string[]) {
  const [file = '', name = ''] = target.split('#')
  const found = sources.filter((path) => basename(path) === file)
  if (found.length !== 1) throw new Error(`引用元の ${file} が${found.length}件見つかりました。1件に決まる必要があります。`)
  const source = await readFile(found[0]!, 'utf8')
  const code = source.includes(`#region ${name}\n`)
    ? findRegion(source, name, file)
    : findMember(source, name, file)
  const language = file.endsWith('.cs') ? 'csharp' : 'ts'
  return `::: code-group\n\n\`\`\`${language} [${file}]\n${code}\n\`\`\`\n\n:::`
}

/** 実装に書かれた理由を、書き写さずに引用する。 */
function quoteReason(name: string) {
  const remarks = findComment(resolveName(name), 'remarks')
  if (!remarks) throw new Error(`${name} に理由（remarks）がありません。`)
  const body = renderComment(remarks, '../csharp/')
  return `::: info ${name} に書かれた理由\n\n${body}\n\n:::`
}

/** 本文の `[[Loan.Extend]]` を、リファレンスへのリンクにする。 */
async function linkNames(line: string) {
  const typescript = join(generated, 'typescript')
  const files = await readdir(typescript, { recursive: true })
  return line.replace(/\[\[(.+?)\]\]/g, (_, name: string) => {
    // 両方の言語にある名前は、原本である C# を指す
    const page = files.find((file) => basename(file) === `${name}.md`)
    if (page && !comments.includes(`.${name}">`)) return `[${name}](${encodeURI(`../typescript/${page}`)})`
    return linkTo(resolveName(name).slice(2), '../csharp/', name)
  })
}

/** `Loan.Extend` のような短い名前から、コンパイラの XML での正式な識別子を探す。 */
function resolveName(name: string) {
  const kind = name.includes('.') ? '[MPF]' : 'T'
  const pattern = new RegExp(`<member name="(${kind}:(?:\\w+\\.)*${name.replaceAll('.', '\\.')}(?:\\([^"]*)?)">`, 'g')
  const ids = [...comments.matchAll(pattern)].map((match) => match[1]!)
  if (ids.length !== 1) throw new Error(`${name} に当たる説明が${ids.length}件見つかりました。1件に決まる必要があります。`)
  return ids[0]!
}

/** 引用できる実装のファイルの一覧。 */
async function listSources() {
  const roots = [backend, frontend].map(async (root) =>
    (await readdir(root, { recursive: true })).map((file) => join(root, file)),
  )
  return (await Promise.all(roots))
    .flat()
    .filter((path) => /\.(cs|tsx?)$/.test(path) && !/[\\/](bin|obj)[\\/]/.test(path))
}

function findRegion(source: string, name: string, file: string) {
  const body = source.match(new RegExp(`#region ${name}\\n([\\s\\S]*?)\\n[ \\t]*#endregion`))?.[1]
  if (!body) throw new Error(`${file} に #region ${name} がありません。`)
  return dedent(body)
}

/** 宣言の行から、対応する閉じ括弧か文の終わりまでを取り出す。 */
function findMember(source: string, name: string, file: string) {
  const start = source.search(new RegExp(`^[ \\t]*(?:public|internal|private|export) [^\\n;=]*\\b${name}\\(`, 'm'))
  if (start < 0) throw new Error(`${file} に ${name} がありません。`)
  let depth = 0
  let isExpression = false
  for (let i = start; i < source.length; i++) {
    const char = source[i]!
    if ('({['.includes(char)) depth++
    if (')}]'.includes(char)) depth--
    if (depth > 0) continue
    if (source.startsWith('=>', i)) isExpression = true
    if (char === ';' || (char === '}' && !isExpression)) return dedent(source.slice(start, i + 1))
  }
  throw new Error(`${file} の ${name} の終わりが見つかりません。`)
}

function dedent(code: string) {
  const lines = code.split('\n')
  const indent = Math.min(...lines.filter((line) => line.trim()).map((line) => line.search(/\S/)))
  return lines.map((line) => line.slice(indent)).join('\n')
}

/** Scalar を静的ファイルとして置き、API サーバーなしでも仕様を読めるようにする。 */
async function weaveScalar() {
  const target = join(generated, 'public/scalar')
  await mkdir(target, { recursive: true })
  const entry = createRequire(import.meta.url).resolve('@scalar/api-reference')
  await copyFile(join(entry, '../browser/standalone.js'), join(target, 'standalone.js'))
  await writeFile(
    join(target, 'index.html'),
    `<!doctype html>
<html lang="ja">
  <head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>備品貸出 API</title>
  </head>
  <body>
    <div id="app"></div>
    <script src="./standalone.js"></script>
    <script>
      Scalar.createApiReference('#app', {
        url: '../openapi/lending.json',
        servers: [{ url: 'http://localhost:5080' }],
        withDefaultFonts: false,
        telemetry: false,
        // 外部サービスへ送る機能は出さない
        showDeveloperTools: 'never',
        agent: { disabled: true },
        // 試し打ちは、API を起動したときの /scalar で行う
        hideTestRequestButton: true,
      })
    </script>
  </body>
</html>
`,
  )
}

/** 入口ページと、Scalar・Storybook を埋め込むページを作る。 */
async function weavePortal() {
  const frontmatter = {
    layout: 'home',
    hero: {
      name: '備品貸出',
      text: 'コードから読む仕様',
      tagline: 'すべての説明は、C# と TypeScript のコメントから生成しています。',
      actions: [
        { theme: 'brand', text: '読み物から始める', link: '/stories/borrow-to-return' },
        { theme: 'alt', text: '全体の構造を見る', link: '/architecture' },
      ],
    },
    features: [
      { title: '全体の構造', details: '層の役割と、依存の向き', link: '/architecture' },
      { title: '業務ルール', details: '貸出の一生と、ルールの理由', link: '/csharp/Lending.Domain' },
      { title: 'データベース', details: 'ER 図と、制約の理由', link: '/database' },
      { title: 'HTTP API', details: '呼び出し方と、断られる条件', link: '/api' },
      { title: '画面のロジック', details: '表示の言葉と、API の呼び出し口', link: '/typescript/' },
      { title: '画面の部品', details: '状態ごとの見た目と、操作', link: '/ui' },
    ],
  }
  await writeFile(join(generated, 'index.md'), `---\n${JSON.stringify(frontmatter)}\n---\n`)
  await writeFile(join(generated, 'api.md'), embed('HTTP API', '/scalar/index.html'))
  await writeFile(join(generated, 'ui.md'), embed('画面の部品', '/storybook/index.html'))
}

function embed(title: string, src: string) {
  return `---\ntitle: ${title}\nlayout: page\n---\n\n<EmbeddedReference title="${title}" src="${src}" />\n`
}

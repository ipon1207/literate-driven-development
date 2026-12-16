/** 入口ページと、Scalar・Storybook を埋め込むページを作る。 */
import { copyFile } from 'node:fs/promises'
import { createRequire } from 'node:module'
import { join } from 'node:path'
import { writeText } from './markdown.ts'
import { generated } from './paths.ts'

/** Scalar を静的ファイルとして置き、API サーバーなしでも仕様を読めるようにする。 */
export async function weaveScalar() {
  const target = join(generated, 'public/scalar')
  await writeText(
    'public/scalar/index.html',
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
  const entry = createRequire(import.meta.url).resolve('@scalar/api-reference')
  await copyFile(join(entry, '../browser/standalone.js'), join(target, 'standalone.js'))
}

/** 入口ページと、Scalar・Storybook を埋め込むページを作る。 */
export async function weavePortal() {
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
      { title: '操作', details: 'できることと、画面からテーブルまでの経路', link: '/features/' },
      { title: '全体の構造', details: '層の役割と、依存の向き', link: '/architecture' },
      { title: 'データベース', details: 'ER 図と、制約の理由', link: '/database' },
      { title: '業務ルールと C#', details: 'ルールの理由と、型の説明', link: '/csharp/Lending.Domain' },
      { title: 'HTTP API', details: '呼び出し方と、断られる条件', link: '/api' },
      { title: '画面の部品', details: '状態ごとの見た目と、操作', link: '/ui' },
    ],
  }
  await writeText('index.md', `---\n${JSON.stringify(frontmatter)}\n---\n`)
  await writeText('api.md', embed('HTTP API', '/scalar/index.html'))
  await writeText('ui.md', embed('画面の部品', '/storybook/index.html'))
}

function embed(title: string, src: string) {
  return `---\ntitle: ${title}\nlayout: page\n---\n\n<EmbeddedReference title="${title}" src="${src}" />\n`
}

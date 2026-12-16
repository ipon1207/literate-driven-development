import { existsSync, readFileSync } from 'node:fs'
import { fileURLToPath } from 'node:url'
import { defineConfig } from 'vitepress'

/** 生成されたページの一覧を読む。未生成なら、次にすることを伝えて止める。 */
function sidebar(path: string) {
  const file = fileURLToPath(new URL(`../.generated/${path}`, import.meta.url))
  if (!existsSync(file)) throw new Error(`${path} がありません。先に npm run docs:generate を実行してください。`)
  return JSON.parse(readFileSync(file, 'utf8'))
}

export default defineConfig({
  srcDir: '.generated',
  // GitHub Pages ではリポジトリ名の下に置かれるので、公開時だけ差し替える
  base: `${process.env.DOCS_BASE ?? ''}/`,
  lang: 'ja',
  title: '備品貸出',
  description: 'コードのコメントから生成したリファレンス',
  // メニューを全ページに埋め込むと、ページ数の2乗で容量が増えるため、共通のファイルに出す
  metaChunk: true,
  markdown: {
    config(md) {
      const fence = md.renderer.rules.fence!
      md.renderer.rules.fence = (tokens, index, ...rest) => {
        const token = tokens[index]!
        return token.info.trim() === 'mermaid'
          ? `<MermaidDiagram code="${encodeURIComponent(token.content)}" />`
          : fence(tokens, index, ...rest)
      }
    },
  },
  themeConfig: {
    nav: [
      { text: '読み物', items: sidebar('stories/index.json') },
      { text: '操作', link: '/features/', activeMatch: '/features/' },
      { text: '全体の構造', link: '/architecture' },
      { text: 'データベース', link: '/database' },
      {
        text: 'リファレンス',
        items: [
          { text: '業務ルールと C#', link: '/csharp/Lending.Domain' },
          { text: 'HTTP API', link: '/api' },
          { text: '画面のコード', link: '/typescript/' },
          { text: '画面の部品', link: '/ui' },
        ],
      },
    ],
    sidebar: {
      '/features/': sidebar('features/sidebar.json'),
      '/csharp/': sidebar('csharp/sidebar.json'),
      '/typescript/': sidebar('typescript/typedoc-sidebar.json'),
    },
    outline: { level: [2, 3], label: 'このページの内容' },
    docFooter: { prev: '前へ', next: '次へ' },
    search: { provider: 'local' },
  },
})

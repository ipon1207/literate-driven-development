/** 参照の設定とソースコードから、依存関係の図を作る。 */
import { readdir, readFile } from 'node:fs/promises'
import { join } from 'node:path'
import { readNamespaceDoc } from './comments.ts'
import { listLayers } from './frontend.ts'
import { mermaid, readJson, writePage } from './markdown.ts'
import { backend } from './paths.ts'

const DOMAIN = 'Lending.Domain.'

export async function weaveArchitecture() {
  const projects = await readProjects()
  const { dependencies } = await readJson<{ dependencies: { from: string; to: string }[] }>('model/slices.json')
  const rules = dependencies
    .filter(({ from, to }) => from.startsWith(DOMAIN) && to.startsWith(DOMAIN))
    .map(({ from, to }) => [from.slice(DOMAIN.length), to.slice(DOMAIN.length)] as const)
  const areas = [...new Set(rules.flat())]
  const layers = listLayers()

  await writePage('architecture', '全体の構造', [
    '矢印は「使う側」から「使われる側」に向かう。',
    '## バックエンド',
    mermaid([
      'flowchart LR',
      ...projects.flatMap(({ name, references }) => references.map((reference) => `  ${name} --> ${reference}`)),
    ]),
    ...projects.map(({ name }) => {
      const { title, body } = readNamespaceDoc(name, './csharp/')
      return `### [${name}](./csharp/${name})\n\n${title}。\n\n${body}`
    }),
    '## 業務ルールどうしの関係',
    mermaid([
      'flowchart LR',
      ...areas.map((area) => `  ${area}["${readNamespaceDoc(DOMAIN + area).title}"]`),
      ...rules.map(([from, to]) => `  ${from} --> ${to}`),
    ]),
    '## フロントエンド',
    '上の層だけが下の層を使える。同じ層のスライスどうしは参照しない。',
    [
      '| 層 | スライス |',
      '| --- | --- |',
      ...layers.map(({ layer, slices }) => `| ${layer} | ${slices.join('、')} |`),
    ].join('\n'),
  ])
}

async function readProjects() {
  const entries = await readdir(backend, { withFileTypes: true })
  const projects = entries
    .filter((entry) => entry.isDirectory())
    .map(async ({ name }) => {
      const project = await readFile(join(backend, name, `${name}.csproj`), 'utf8')
      const references = [...project.matchAll(/<ProjectReference Include="[^"]*?([^/\\"]+)\.csproj"/g)]
      return { name, references: references.map((match) => match[1]!) }
    })
  // 使われる側から順に読んでもらう
  return (await Promise.all(projects)).sort((a, b) => a.references.length - b.references.length)
}

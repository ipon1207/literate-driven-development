/** 操作ごとに、画面からテーブルまでの経路をまとめたページを作る。 */
import { readNamespaceDoc, readOperationDoc } from './comments.ts'
import { traceToPages } from './frontend.ts'
import { mermaid, readJson, writeJson, writePage } from './markdown.ts'

/** 利用者ができる操作1つ。C# のスライスと、OpenAPI の定義を合わせたもの。 */
export interface Operation {
  name: string
  area: string
  namespace: string
  title: string
  body: string
  method: string
  path: string
  link: string
  entities: string[]
}

interface Slices {
  operations: { namespace: string; type: string; entities: string[] }[]
  dependencies: { from: string; to: string }[]
}

interface OpenApi {
  paths: Record<string, Record<string, { operationId: string }>>
  tags?: { name: string; 'x-displayName': string; description: string }[]
}

const FEATURES = 'Lending.Api.Features'

export async function readOperations(): Promise<Operation[]> {
  const { operations } = await readJson<Slices>('model/slices.json')
  const api = await readJson<OpenApi>('public/openapi/lending.json')
  const routes = Object.entries(api.paths).flatMap(([path, methods]) =>
    Object.entries(methods).map(([method, { operationId }]) => ({ path, method: method.toUpperCase(), operationId })),
  )
  return operations.map(({ namespace, type, entities }) => {
    const [area = '', name = ''] = namespace.replace(`${FEATURES}.`, '').split('.')
    const route = routes.find(({ operationId }) => operationId === name)
    if (!route) throw new Error(`${namespace} に当たる API が OpenAPI にありません。`)
    const { title, body } = readOperationDoc(type, '../csharp/')
    const link = `/features/${area.toLowerCase()}#${name.toLowerCase()}`
    return { name, area, namespace, title, body, link, entities, method: route.method, path: route.path }
  })
}

export async function weaveFeatures(operations: Operation[]) {
  const tables = new Map(
    (await readJson<{ name: string; type: string }[]>('model/schema.json')).map(({ name, type }) => [type, name]),
  )
  const areas = [...Map.groupBy(operations, (operation) => operation.area)].map(([area, members]) => ({
    area,
    members,
    link: `/features/${area.toLowerCase()}`,
    ...readNamespaceDoc(`${FEATURES}.${area}`, '../csharp/'),
  }))

  for (const { area, members, title, body } of areas) {
    await writePage(`features/${area.toLowerCase()}`, title, [
      body,
      ...members.flatMap((operation) => describeOperation(operation, tables)),
    ])
  }
  await writePage('features/index', '操作の一覧', [
    '利用者ができることを、業務ごとにまとめた。操作を選ぶと、画面からテーブルまでの経路が見える。',
    ...areas.flatMap(({ title, link, members }) => [
      `## [${title}](${link})`,
      [
        '| 操作 | 呼び出し | 使うページ |',
        '| --- | --- | --- |',
        ...members.map((operation) => {
          const pages = new Set(traceToPages(operation.method, operation.path).links.flat().filter(isPage))
          return `| [${operation.title}](${operation.link}) | \`${operation.method} ${operation.path}\` | ${[...pages].map((page) => page.split('/')[1]).join('、') || 'なし'} |`
        }),
      ].join('\n'),
    ]),
  ])
  await writeJson('features/sidebar.json', [
    { text: '操作の一覧', link: '/features/' },
    ...areas.map(({ title, link, members }) => ({
      text: title,
      link,
      collapsed: false,
      items: members.map((operation) => ({ text: operation.title, link: operation.link })),
    })),
  ])
}

const isPage = (slice: string) => slice.startsWith('pages/')

function describeOperation(operation: Operation, tables: Map<string, string>) {
  const { callers, links } = traceToPages(operation.method, operation.path)
  const screen = [...new Set([...callers, ...links.flat()])]
  const used = operation.entities.map((entity) => tables.get(entity)!)
  const id = (text: string) => text.replace(/\W/g, '_')
  return [
    `## ${operation.title} {#${operation.name.toLowerCase()}}`,
    operation.body,
    mermaid([
      'flowchart LR',
      ...screen.map((slice) => `  ${id(slice)}["${slice}"]`),
      `  api(["${operation.method} ${operation.path}"])`,
      ...links.map(([user, target]) => `  ${id(user)} --> ${id(target)}`),
      ...callers.map((slice) => `  ${id(slice)} --> api`),
    ]),
    screen.length ? '' : '画面からは、まだ使われていない。',
    `使うテーブル: ${used.map((table) => `[${table}](/database#${table})`).join('、')}`,
    `実装: [${operation.namespace}](../csharp/${operation.namespace}.md)`,
  ].filter(Boolean)
}

/** Scalar の分類に、業務の名前と説明を付ける。 */
export async function labelApiTags(operations: Operation[]) {
  const api = await readJson<OpenApi>('public/openapi/lending.json')
  api.tags = [...new Set(operations.map((operation) => operation.area))].map((area) => {
    const { title, body } = readNamespaceDoc(`${FEATURES}.${area}`)
    return { name: area, 'x-displayName': title, description: body }
  })
  await writeJson('public/openapi/lending.json', api)
}

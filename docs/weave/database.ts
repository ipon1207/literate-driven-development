/** EF Core のモデルから、ER 図とテーブルの説明を作る。 */
import { comments, findComment, readNamespaceDoc, renderComment } from './comments.ts'
import type { Operation } from './features.ts'
import { mermaid, readJson, writePage } from './markdown.ts'

export interface Table {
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

/** 1枚の ER 図に載せるテーブルの上限。超えると線が追えなくなる。 */
const MAX_TABLES_PER_DIAGRAM = 12

/** 図は業務のまとまり（名前空間）ごとに分け、全体図にはテーブルの名前だけを載せる。 */
export async function weaveDatabase(operations: Operation[]) {
  const tables = await readJson<Table[]>('model/schema.json')
  const groups = Map.groupBy(tables, (table) => table.group)
  const sections = [...groups].flatMap(([group, members]) => [
    `## ${readNamespaceDoc(group).title}`,
    drawEr(group, members),
    ...members.map((table) => describeTable(table, operations)),
  ])
  await writePage('database', 'データベース', [
    '線の端の記号は件数を表す。縦棒は1、丸は0、三つまたは複数を指す。',
    ...(tables.length <= MAX_TABLES_PER_DIAGRAM
      ? [mermaid(['erDiagram', ...tables.map((table) => `  ${table.name}`), ...tables.flatMap(drawRelations)])]
      : []),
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
    ...members.flatMap(drawRelations),
  ])
}

function drawRelations(table: Table) {
  return table.foreignKeys.map(
    (key) =>
      `  ${key.parent} ${key.isRequired ? '||' : '|o'}--${key.isUnique ? 'o|' : 'o{'} ${table.name} : "${key.verb}"`,
  )
}

function describeTable(table: Table, operations: Operation[]) {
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
  const users = operations
    .filter((operation) => operation.entities.includes(table.type))
    .map((operation) => `[${operation.title}](${operation.link})`)
  return [
    `### ${table.name}`,
    renderComment(findComment(`T:${table.type}`, 'summary') ?? '', './csharp/'),
    ...(remarks ? [renderComment(remarks, './csharp/')] : []),
    ['| 列 | 型 | 空 | 説明 |', '| --- | --- | --- | --- |', ...rows].join('\n'),
    `使う操作: ${users.join('、')}`,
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

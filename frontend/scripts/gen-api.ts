/**
 * OpenAPI から TypeScript の型を作る。
 *
 * openapi-typescript が付ける `@description` は TypeDoc にないタグなので、
 * 通常のコメント文に直し、C# の説明が TypeDoc の本文として出るようにする。
 * `Format: date` のような機械向けの行は、説明の邪魔になるので取り除く。
 */
import { writeFile } from 'node:fs/promises'
import openapiTS, { astToString } from 'openapi-typescript'

const source = new URL('../../docs/.generated/public/openapi/lending.json', import.meta.url)
const output = new URL('../src/shared/api/schema.gen.ts', import.meta.url)

const code = astToString(await openapiTS(source))
  .replaceAll('@description ', '')
  .replace(/^ *\* Format: .*\n/gm, '')
await writeFile(output, `// 自動生成。説明を直すときは C# のコメントを直す。\n${code}`)

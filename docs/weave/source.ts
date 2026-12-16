/** 実装のファイルから、引用するコードを抜き出す。 */
import { readdir, readFile } from 'node:fs/promises'
import { join } from 'node:path'
import { backend, frontend } from './paths.ts'

const sources = await listSources()

/** 引用できる実装のファイルの一覧。 */
async function listSources() {
  const roots = [backend, frontend].map(async (root) =>
    (await readdir(root, { recursive: true })).map((file) => join(root, file)),
  )
  return (await Promise.all(roots))
    .flat()
    .filter((path) => /\.(cs|tsx?)$/.test(path) && !/[\\/](bin|obj)[\\/]/.test(path))
}

/** `Loan.cs#Extend` の形で指されたメソッドか region を、実装のファイルから抜き出す。 */
export async function quoteCode(target: string) {
  const [file = '', name = ''] = target.split('#')
  const found = sources.filter((path) => path.endsWith(`/${file}`))
  if (found.length !== 1) {
    throw new Error(`引用元の ${file} が${found.length}件見つかりました。フォルダー名を足して1件に決めてください。`)
  }
  const source = await readFile(found[0]!, 'utf8')
  const code = source.includes(`#region ${name}\n`)
    ? findRegion(source, name, file)
    : findMember(source, name, file)
  const language = file.endsWith('.cs') ? 'csharp' : 'ts'
  return `::: code-group\n\n\`\`\`${language} [${file}]\n${code}\n\`\`\`\n\n:::`
}

export function findRegion(source: string, name: string, file: string) {
  const body = source.match(new RegExp(`#region ${name}\\n([\\s\\S]*?)\\n[ \\t]*#endregion`))?.[1]
  if (!body) throw new Error(`${file} に #region ${name} がありません。`)
  return dedent(body)
}

/** 宣言の行から、対応する閉じ括弧か文の終わりまでを取り出す。 */
function findMember(source: string, name: string, file: string) {
  const start = source.search(new RegExp(`^[ \\t]*(?:public|internal|private|export) [^\\n;=(]*\\b${name}(?:\\(| =>| \\{)`, 'm'))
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

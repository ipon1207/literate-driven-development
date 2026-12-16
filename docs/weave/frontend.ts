/** フロントエンドの import をたどり、API の呼び出しがどのページに行き着くかを調べる。 */
import { readdir, readFile } from 'node:fs/promises'
import { dirname, join, relative } from 'node:path'
import { frontend } from './paths.ts'

/** FSD の層。上の層だけが下の層を使える。 */
const LAYERS = ['app', 'pages', 'widgets', 'features', 'entities', 'shared']
/** 見本を必須にしない層。ページは部品を並べるだけで、通信と画面遷移がないと成り立たないため。 */
const WITHOUT_STORIES = ['app', 'pages']

const files = await readFiles()
/** ファイルから、それを使うファイルへの対応。 */
const users = findUsers()

async function readFiles() {
  const paths = (await readdir(frontend, { recursive: true })).filter(
    (path) => /\.tsx?$/.test(path) && !/\.(stories|test|gen)\./.test(path),
  )
  return new Map(
    await Promise.all(paths.map(async (path) => [path, await readFile(join(frontend, path), 'utf8')] as const)),
  )
}

function findUsers() {
  const result = new Map<string, Set<string>>()
  for (const [file, source] of files) {
    // 型だけの参照は、実行時の経路ではないので数えない
    for (const [, names = '', from = ''] of source.matchAll(/^import \{([^}]+)\} from '((?:@\/|\.)[^']+)'/gm)) {
      for (const name of names.split(',').map((text) => text.trim())) {
        if (!name || name.startsWith('type ')) continue
        const target = resolve(file, from, name)
        result.set(target, (result.get(target) ?? new Set()).add(file))
      }
    }
  }
  return result
}

/** 読み込まれた名前が、実際に書かれているファイルを探す。スライスの index.ts は通り抜ける。 */
function resolve(file: string, from: string, name: string) {
  if (from.startsWith('.')) return join(dirname(file), from)
  const index = `${from.replace('@/', '')}/index.ts`
  for (const [, names = '', path = ''] of (files.get(index) ?? '').matchAll(/export (?:type )?\{([^}]+)\} from '([^']+)'/g)) {
    if (names.split(',').some((text) => text.trim().replace('type ', '') === name)) return join(dirname(index), path)
  }
  throw new Error(`${file} が使う ${name} を ${from} から見つけられません。`)
}

/** `features/extend-loan` のような、層とスライスの名前。公開の窓口（index.ts）がある所までをスライスとみなす。 */
function sliceOf(file: string) {
  let folder = dirname(file)
  while (folder !== '.' && !files.has(`${folder}/index.ts`)) folder = dirname(folder)
  return folder
}

/** API の呼び出しからページまでの経路を、スライスどうしのつながりとして返す。 */
export function traceToPages(method: string, path: string) {
  const callers = [...files].filter(([, source]) => source.includes(`http.${method}('${path}'`)).map(([file]) => file)
  const links = new Set<string>()
  const visited = new Set<string>()
  const queue = [...callers]
  for (const file of queue) {
    if (visited.has(file)) continue
    visited.add(file)
    for (const user of users.get(file) ?? []) {
      if (user.startsWith('app/')) continue
      if (sliceOf(user) !== sliceOf(file)) links.add(`${sliceOf(user)} ${sliceOf(file)}`)
      queue.push(user)
    }
  }
  return {
    callers: [...new Set(callers.map(sliceOf))],
    links: [...links].map((link) => link.split(' ') as [string, string]),
  }
}

/** 層ごとのスライスの一覧。app は全体を組み立てるだけで、スライスを持たない。 */
export function listLayers() {
  const slices = new Set([...files.keys()].map(sliceOf))
  return LAYERS.filter((layer) => layer !== 'app').map((layer) => ({
    layer,
    slices: [...slices].filter((slice) => slice.startsWith(`${layer}/`)).map((slice) => slice.slice(layer.length + 1)).sort(),
  }))
}

/** 見本のない部品があれば、生成を止める。 */
export async function checkStories() {
  const written = new Set(await readdir(frontend, { recursive: true }))
  const missing = [...files.keys()].filter(
    (file) =>
      file.endsWith('.tsx') &&
      !WITHOUT_STORIES.some((layer) => file.startsWith(`${layer}/`)) &&
      !written.has(file.replace('.tsx', '.stories.tsx')),
  )
  if (missing.length) throw new Error(`Storybook の見本がない部品があります。\n${missing.map((file) => `  ${relative('', file)}`).join('\n')}`)
}

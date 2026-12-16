/** テストとして書かれた読み物を、ページにする。 */
import { readdir, readFile } from 'node:fs/promises'
import { basename, join } from 'node:path'
import { comments, findComment, linkTo, renderComment, resolveName } from './comments.ts'
import { writeJson, writePage } from './markdown.ts'
import { generated, stories } from './paths.ts'
import { findRegion, quoteCode } from './source.ts'

export async function weaveStories() {
  const index: { text: string; link: string }[] = []
  for (const file of (await readdir(stories)).filter((name) => name.endsWith('Story.cs')).sort()) {
    const source = await readFile(join(stories, file), 'utf8')
    const title = source.match(/<summary>(.+?)<\/summary>/)?.[1]
    if (!title) throw new Error(`${file} に題名（summary）がありません。`)
    const name = file
      .replace('Story.cs', '')
      .replace(/(?<!^)([A-Z])/g, '-$1')
      .toLowerCase()
    await writePage(`stories/${name}`, title, await tellStory(findRegion(source, 'Story', file)))
    index.push({ text: title, link: `/stories/${name}` })
  }
  await writeJson('stories/index.json', index)
}

/** 行コメントを本文に、残りをコードブロックにする。 */
async function tellStory(story: string) {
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
      if (directive === '引用') return quoteCode(target)
      if (directive === '理由') return quoteReason(target)
      return linkNames(line)
    })
    return (await Promise.all(told)).join('\n').trim()
  })
  return Promise.all(sections)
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

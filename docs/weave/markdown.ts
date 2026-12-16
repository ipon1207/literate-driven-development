import { mkdir, readFile, writeFile } from 'node:fs/promises'
import { dirname, join } from 'node:path'
import { generated } from './paths.ts'

export function mermaid(lines: string[]) {
  return `\`\`\`mermaid\n${lines.join('\n')}\n\`\`\``
}

export async function writePage(name: string, title: string, sections: string[]) {
  await writeText(`${name}.md`, `${[`# ${title}`, ...sections].join('\n\n')}\n`)
}

export async function writeJson(name: string, value: unknown) {
  await writeText(name, JSON.stringify(value, null, 2))
}

export async function writeText(name: string, text: string) {
  const path = join(generated, name)
  await mkdir(dirname(path), { recursive: true })
  await writeFile(path, text)
}

export async function readJson<T>(name: string): Promise<T> {
  return JSON.parse(await readFile(join(generated, name), 'utf8'))
}

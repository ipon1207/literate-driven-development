import { join } from 'node:path'

const root = join(import.meta.dirname, '../..')

/** 生成物の置き場所。VitePress はここを読む。 */
export const generated = join(root, 'docs/.generated')
export const csharp = join(generated, 'csharp')
export const backend = join(root, 'backend/src')
export const frontend = join(root, 'frontend/src')
export const stories = join(root, 'backend/tests/Lending.Api.Tests/Stories')

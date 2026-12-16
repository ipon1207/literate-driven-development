/**
 * 各ツールの出力を、VitePress の1つのサイトに編み上げる。
 *
 * ここに置くのは変換とページの並びだけ。製品の説明は書かない。
 * 説明を直したくなったら、C# か TypeScript のコメントを直す。
 */
import { weaveArchitecture } from './architecture.ts'
import { weaveCSharp } from './csharp.ts'
import { weaveDatabase } from './database.ts'
import { labelApiTags, readOperations, weaveFeatures } from './features.ts'
import { checkStories } from './frontend.ts'
import { weavePortal, weaveScalar } from './portal.ts'
import { weaveStories } from './stories.ts'

await checkStories()
const operations = await readOperations()
await weaveCSharp()
await weaveFeatures(operations)
await weaveArchitecture()
await weaveDatabase(operations)
await weaveStories()
await labelApiTags(operations)
await weaveScalar()
await weavePortal()

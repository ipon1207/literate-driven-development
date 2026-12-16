// @vitest-environment jsdom
import { composeStories, setProjectAnnotations } from '@storybook/react-vite'
import { describe, test } from 'vitest'
import preview from '../.storybook/preview.tsx'

setProjectAnnotations(preview)

// 見本はすべて、ここでテストとしても動く。見本を足せばテストも増える
const modules = import.meta.glob<Parameters<typeof composeStories>[0]>('../src/**/*.stories.tsx', { eager: true })

for (const [path, module] of Object.entries(modules)) {
  describe(path.replace('../src/', ''), () => {
    for (const [name, story] of Object.entries(composeStories(module))) {
      test(name, () => (story as { run: () => Promise<void> }).run())
    }
  })
}

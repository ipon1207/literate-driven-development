import type { Meta, StoryObj } from '@storybook/react-vite'
import { expect } from 'storybook/test'
import { QueryView } from './QueryView.tsx'

const meta = {
  title: 'shared/QueryView',
  component: QueryView<string>,
  args: { children: (text: string) => <p>{text}</p>, query: { error: null } },
} satisfies Meta<typeof QueryView<string>>

export default meta
type Story = StoryObj<typeof meta>

/** まだ何も届いていない。 */
export const Loading: Story = {
  play: ({ canvas }) => expect(canvas.getByText('読み込み中')).toBeVisible(),
}

/** 内容が届いた。 */
export const Loaded: Story = { args: { query: { data: '備品が3点あります。', error: null } } }

/** 最初の読み込みに失敗した。待っても届かないので、読み込み中とは見せない。 */
export const Failed: Story = {
  args: { query: { error: new Error('通信に失敗しました。') } },
  play: async ({ canvas }) => {
    await expect(canvas.getByRole('alert')).toBeVisible()
    await expect(canvas.queryByText('読み込み中')).toBeNull()
  },
}

/** 取り直しに失敗した。前の内容は残る。 */
export const Stale: Story = {
  args: { query: { data: '備品が3点あります。', error: new Error('通信に失敗しました。') } },
  play: async ({ canvas }) => {
    await expect(canvas.getByRole('alert')).toBeVisible()
    await expect(canvas.getByText('備品が3点あります。')).toBeVisible()
  },
}

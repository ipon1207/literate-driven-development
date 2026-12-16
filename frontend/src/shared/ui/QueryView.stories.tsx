import type { Meta, StoryObj } from '@storybook/react-vite'
import { QueryView } from './QueryView.tsx'

const meta = {
  title: 'shared/QueryView',
  component: QueryView<string>,
  args: { children: (text: string) => <p>{text}</p>, query: { error: null } },
} satisfies Meta<typeof QueryView<string>>

export default meta
type Story = StoryObj<typeof meta>

/** まだ何も届いていない。 */
export const Loading: Story = {}

/** 内容が届いた。 */
export const Loaded: Story = { args: { query: { data: '備品が3点あります。', error: null } } }

/** 取り直しに失敗した。前の内容は残る。 */
export const Stale: Story = {
  args: { query: { data: '備品が3点あります。', error: new Error('通信に失敗しました。') } },
}

import type { Meta, StoryObj } from '@storybook/react-vite'
import { StatusBadge } from './StatusBadge.tsx'

const meta = {
  title: '貸出/状態ラベル',
  component: StatusBadge,
} satisfies Meta<typeof StatusBadge>

export default meta
type Story = StoryObj<typeof meta>

/** 期限内。目立たせる必要がないので、落ち着いた色にする。 */
export const Active: Story = { name: '貸出中', args: { status: 'Active' } }

/** 利用者の行動が必要な唯一の状態なので、警告色を使う。 */
export const Overdue: Story = { name: '期限切れ', args: { status: 'Overdue' } }

/** 終わった貸出。一覧の中で後ろに引いて見えるようにする。 */
export const Returned: Story = { name: '返却済み', args: { status: 'Returned' } }

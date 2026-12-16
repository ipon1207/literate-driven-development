import type { Meta, StoryObj } from '@storybook/react-vite'
import { expect } from 'storybook/test'
import { LoanStatusBadge } from './LoanStatusBadge.tsx'

const meta = { title: 'entities/loan/LoanStatusBadge', component: LoanStatusBadge } satisfies Meta<typeof LoanStatusBadge>

export default meta
type Story = StoryObj<typeof meta>

/** 期限内。目立たせる必要がないので、落ち着いた色にする。 */
export const Active: Story = {
  args: { status: 'Active' },
  play: ({ canvas }) => expect(canvas.getByText('貸出中')).toHaveClass('badge--good'),
}

/** 利用者の行動が必要な唯一の状態なので、警告色を使う。 */
export const Overdue: Story = {
  args: { status: 'Overdue' },
  play: ({ canvas }) => expect(canvas.getByText('期限切れ')).toHaveClass('badge--warn'),
}

/** 終わった貸出。一覧の中で後ろに引いて見えるようにする。 */
export const Returned: Story = {
  args: { status: 'Returned' },
  play: ({ canvas }) => expect(canvas.getByText('返却済み')).toHaveClass('badge--calm'),
}

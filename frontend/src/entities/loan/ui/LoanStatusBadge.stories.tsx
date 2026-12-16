import type { Meta, StoryObj } from '@storybook/react-vite'
import { LoanStatusBadge } from './LoanStatusBadge.tsx'

const meta = { title: 'entities/loan/LoanStatusBadge', component: LoanStatusBadge } satisfies Meta<typeof LoanStatusBadge>

export default meta
type Story = StoryObj<typeof meta>

/** 期限内。目立たせる必要がないので、落ち着いた色にする。 */
export const Active: Story = { args: { status: 'Active' } }

/** 利用者の行動が必要な唯一の状態なので、警告色を使う。 */
export const Overdue: Story = { args: { status: 'Overdue' } }

/** 終わった貸出。一覧の中で後ろに引いて見えるようにする。 */
export const Returned: Story = { args: { status: 'Returned' } }

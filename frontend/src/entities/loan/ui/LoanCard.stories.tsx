import type { Meta, StoryObj } from '@storybook/react-vite'
import { expect } from 'storybook/test'
import type { Loan } from '../model/loan.ts'
import { LoanCard } from './LoanCard.tsx'

const loan: Loan = {
  id: '3f0c6a52-7f0e-4c0e-9d57-0d9b6f6a1c11',
  equipmentName: 'プロジェクター',
  memberName: '佐藤',
  dueOn: '2026-04-15',
  status: 'Active',
  canExtend: true,
}

const meta = {
  title: 'entities/loan/LoanCard',
  component: LoanCard,
  args: { loan, today: '2026-04-12', actions: <button>返却する</button> },
} satisfies Meta<typeof LoanCard>

export default meta
type Story = StoryObj<typeof meta>

/** 期限内の貸出。 */
export const Active: Story = {}

/** 期限を過ぎた貸出。何日過ぎたかを先に見せる。 */
export const Overdue: Story = {
  args: { loan: { ...loan, status: 'Overdue', canExtend: false }, today: '2026-04-17' },
  play: ({ canvas }) => expect(canvas.getByText('2日超過')).toBeVisible(),
}

/** 返却した後の姿。できる操作はもうない。 */
export const Returned: Story = {
  args: { loan: { ...loan, status: 'Returned', canExtend: false } },
  play: ({ canvas }) => expect(canvas.queryByRole('button')).toBeNull(),
}

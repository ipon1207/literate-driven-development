import type { Meta, StoryObj } from '@storybook/react-vite'
import { fn } from 'storybook/test'
import type { Loan } from '../lending/index.ts'
import { LoanCard } from './LoanCard.tsx'

const loan: Loan = {
  id: '3f0c6a52-7f0e-4c0e-9d57-0d9b6f6a1c11',
  equipmentName: 'プロジェクター',
  borrower: '佐藤',
  dueOn: '2026-04-15',
  status: 'Active',
  canExtend: true,
}

const meta = {
  title: '貸出/貸出カード',
  component: LoanCard,
  args: { loan, today: '2026-04-12', onExtend: fn(), onReturn: fn() },
} satisfies Meta<typeof LoanCard>

export default meta
type Story = StoryObj<typeof meta>

/** 借りた直後の姿。延長も返却もできる。 */
export const Active: Story = { name: '貸出中' }

/** 延長を使い切った後。返却だけができる。 */
export const AlreadyExtended: Story = {
  name: '延長済み',
  args: { loan: { ...loan, dueOn: '2026-04-22', canExtend: false } },
}

/** 期限を過ぎた姿。延長は断られ、返却だけを受け付ける。 */
export const Overdue: Story = {
  name: '期限切れ',
  args: { loan: { ...loan, status: 'Overdue', canExtend: false }, today: '2026-04-17' },
}

/** 返却した後の姿。できる操作はもうない。 */
export const Returned: Story = {
  name: '返却済み',
  args: { loan: { ...loan, status: 'Returned', canExtend: false } },
}

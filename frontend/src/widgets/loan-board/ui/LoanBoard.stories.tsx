import type { Meta, StoryObj } from '@storybook/react-vite'
import { LoanBoard } from './LoanBoard.tsx'

const meta = {
  title: 'widgets/loan-board',
  component: LoanBoard,
  parameters: { queries: { loan: [{ id: '1', equipmentName: 'プロジェクター', memberName: '佐藤', dueOn: '2026-04-15', status: 'Active', canExtend: true }] } },
} satisfies Meta<typeof LoanBoard>

export default meta
type Story = StoryObj<typeof meta>

/** 貸出がある。 */
export const WithLoans: Story = {}

/** まだ誰も借りていない。 */
export const Empty: Story = { parameters: { queries: { loan: [] } } }

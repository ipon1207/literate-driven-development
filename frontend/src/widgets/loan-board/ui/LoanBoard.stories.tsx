import type { Meta, StoryObj } from '@storybook/react-vite'
import { expect } from 'storybook/test'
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
export const Empty: Story = {
  parameters: { queries: { loan: [] } },
  play: ({ canvas }) => expect(canvas.getByText('貸出はまだありません。')).toBeVisible(),
}

/** 返すと一覧を取り直し、できる操作がなくなる。 */
export const Returned: Story = {
  parameters: {
    api: {
      'POST /loans/1/return': { body: {} },
      'GET /loans': {
        body: [{ id: '1', equipmentName: 'プロジェクター', memberName: '佐藤', dueOn: '2026-04-15', status: 'Returned', canExtend: false }],
      },
    },
  },
  play: async ({ canvas, userEvent }) => {
    await userEvent.click(canvas.getByRole('button', { name: '返却する' }))
    await expect(await canvas.findByText('返却済み')).toBeVisible()
    await expect(canvas.queryByRole('button')).toBeNull()
  },
}

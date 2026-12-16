import type { Meta, StoryObj } from '@storybook/react-vite'
import { expect } from 'storybook/test'
import { WaitingList } from './WaitingList.tsx'

const meta = {
  title: 'widgets/waiting-list',
  component: WaitingList,
  parameters: { queries: {
    reservation: [
      { id: '1', equipmentName: 'カメラ', memberName: '鈴木', reservedAt: '2026-04-01T09:00:00Z' },
    ],
  } },
} satisfies Meta<typeof WaitingList>

export default meta
type Story = StoryObj<typeof meta>

/** 待っている人がいる。 */
export const Waiting: Story = {}

/** 誰も待っていない。 */
export const Empty: Story = { parameters: { queries: { reservation: [] } } }

/** 操作すると、一覧から消える。 */
export const Removed: Story = {
  parameters: { api: { 'POST /reservations/1/cancellation': { status: 204 }, 'GET /reservations': { body: [] } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.click(canvas.getByRole('button', { name: '予約を取り消す' }))
    await expect(await canvas.findByText('待っている人はいません。')).toBeVisible()
  },
}

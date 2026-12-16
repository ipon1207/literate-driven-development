import type { Meta, StoryObj } from '@storybook/react-vite'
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

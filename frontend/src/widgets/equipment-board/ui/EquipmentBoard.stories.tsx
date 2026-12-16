import type { Meta, StoryObj } from '@storybook/react-vite'
import { EquipmentBoard } from './EquipmentBoard.tsx'

const meta = {
  title: 'widgets/equipment-board',
  component: EquipmentBoard,
  parameters: { queries: {
    member: [{ id: '1', name: '佐藤' }, { id: '2', name: '鈴木' }],
    equipment: [
      { id: '1', name: 'プロジェクター', categoryName: '映像機器', availability: 'Available', waitingCount: 0 },
      { id: '2', name: 'カメラ', categoryName: '映像機器', availability: 'Held', waitingCount: 1 },
      { id: '3', name: 'モニター', categoryName: '映像機器', availability: 'OnLoan', waitingCount: 0 },
      { id: '4', name: 'マイク', categoryName: '映像機器', availability: 'UnderRepair', waitingCount: 2 },
    ],
  } },
} satisfies Meta<typeof EquipmentBoard>

export default meta
type Story = StoryObj<typeof meta>

/** 状況によって、できる操作が変わる。 */
export const AllStates: Story = {}

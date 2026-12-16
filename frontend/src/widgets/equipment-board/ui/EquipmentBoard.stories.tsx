import type { Meta, StoryObj } from '@storybook/react-vite'
import { expect, within } from 'storybook/test'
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
export const AllStates: Story = {
  play: async ({ canvas }) => {
    await expect(canvas.getByText(/1人が待っています/)).toBeVisible()
    const buttons = canvas.getAllByRole('article').map((card) =>
      within(card)
        .getAllByRole('button')
        .map((button) => button.textContent),
    )
    await expect(buttons).toEqual([
      ['借りる', '修理に出す'],
      ['借りる', '予約する', '修理に出す'],
      ['予約する'],
      ['予約する'],
    ])
  },
}

/** 利用者を読み込めない。選べない理由が分かるようにする。 */
export const NoMembers: Story = {
  parameters: {
    queries: { member: null },
    api: { 'GET /members': { status: 500, body: {} } },
  },
  play: async ({ canvas }) => expect(await canvas.findByRole('alert')).toBeVisible(),
}

/** 開いた直後。備品も利用者もサーバーから読み込む。 */
export const FirstLoad: Story = {
  parameters: {
    queries: { member: null, equipment: null },
    api: {
      'GET /members': { body: [{ id: '1', name: '佐藤' }] },
      'GET /equipment': {
        body: [{ id: '1', name: 'カメラ', categoryName: '映像機器', availability: 'Available', waitingCount: 0 }],
      },
    },
  },
  play: async ({ canvas }) => {
    await expect(await canvas.findByRole('option', { name: '佐藤' })).toBeInTheDocument()
    await expect(canvas.getByText('映像機器')).toBeVisible()
    await expect(canvas.queryByText(/待っています/)).toBeNull()
  },
}

/** 備品が1つもない。 */
export const Empty: Story = {
  parameters: { queries: { equipment: [] } },
  play: ({ canvas }) => expect(canvas.getByText('備品はまだありません。')).toBeVisible(),
}

import type { Meta, StoryObj } from '@storybook/react-vite'
import { expect } from 'storybook/test'
import { RepairList } from './RepairList.tsx'

const meta = {
  title: 'widgets/repair-list',
  component: RepairList,
  parameters: { queries: {
    repair: [{ id: '1', equipmentName: 'マイク', symptom: '音が出ない', startedOn: '2026-04-01' }],
  } },
} satisfies Meta<typeof RepairList>

export default meta
type Story = StoryObj<typeof meta>

/** 修理中の備品がある。 */
export const UnderRepair: Story = {}

/** 修理中の備品はない。 */
export const Empty: Story = { parameters: { queries: { repair: [] } } }

/** 操作すると、一覧から消える。 */
export const Removed: Story = {
  parameters: { api: { 'POST /repairs/1/completion': { status: 204 }, 'GET /repairs': { body: [] } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.click(canvas.getByRole('button', { name: '修理を終える' }))
    await expect(await canvas.findByText('修理中の備品はありません。')).toBeVisible()
  },
}

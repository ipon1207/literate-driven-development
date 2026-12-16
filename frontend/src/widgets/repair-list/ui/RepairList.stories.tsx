import type { Meta, StoryObj } from '@storybook/react-vite'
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

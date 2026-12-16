import type { Meta, StoryObj } from '@storybook/react-vite'
import { OverviewPanel } from './OverviewPanel.tsx'

const meta = {
  title: 'widgets/overview-panel',
  component: OverviewPanel,
  parameters: { queries: { overview: { equipment: 12, onLoan: 5, overdue: 2, waiting: 2, underRepair: 1 } } },
} satisfies Meta<typeof OverviewPanel>

export default meta
type Story = StoryObj<typeof meta>

/** 期限切れがある。 */
export const NeedsAttention: Story = {}

/** 期限切れがない。 */
export const AllWell: Story = { parameters: { queries: { overview: { equipment: 12, onLoan: 5, overdue: 0, waiting: 2, underRepair: 1 } } } }

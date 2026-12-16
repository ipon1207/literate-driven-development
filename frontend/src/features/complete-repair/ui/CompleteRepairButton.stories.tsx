import type { Meta, StoryObj } from '@storybook/react-vite'
import { CompleteRepairButton } from './CompleteRepairButton.tsx'

const meta = {
  title: 'features/complete-repair',
  component: CompleteRepairButton,
  args: { id: '1' },
} satisfies Meta<typeof CompleteRepairButton>

export default meta
type Story = StoryObj<typeof meta>

/** 操作を待っている。 */
export const Ready: Story = {}

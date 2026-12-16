import type { Meta, StoryObj } from '@storybook/react-vite'
import { StartRepairForm } from './StartRepairForm.tsx'

const meta = {
  title: 'features/start-repair',
  component: StartRepairForm,
  args: { equipmentId: '1' },
} satisfies Meta<typeof StartRepairForm>

export default meta
type Story = StoryObj<typeof meta>

/** 操作を待っている。 */
export const Ready: Story = {}

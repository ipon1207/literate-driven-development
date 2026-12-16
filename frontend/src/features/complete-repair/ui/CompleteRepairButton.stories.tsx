import type { Meta, StoryObj } from '@storybook/react-vite'
import { sent } from '#fake-api'
import { expect } from 'storybook/test'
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

/** 押すと修理を終える。 */
export const Submitted: Story = {
  parameters: { api: { 'POST /repairs/1/completion': { status: 204 } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.click(canvas.getByRole('button'))
    await expect(sent).toHaveBeenCalledWith('POST /repairs/1/completion')
  },
}

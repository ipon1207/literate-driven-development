import type { Meta, StoryObj } from '@storybook/react-vite'
import { sent } from '#fake-api'
import { expect } from 'storybook/test'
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

/** 症状を添えて修理に出す。 */
export const Submitted: Story = {
  parameters: { api: { 'POST /repairs': { status: 201, body: {} } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.type(canvas.getByLabelText('症状'), '映らない')
    await userEvent.click(canvas.getByRole('button'))
    await expect(sent).toHaveBeenCalledWith('POST /repairs', { equipmentId: '1', symptom: '映らない' })
  },
}

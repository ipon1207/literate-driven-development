import type { Meta, StoryObj } from '@storybook/react-vite'
import { sent } from '#fake-api'
import { expect } from 'storybook/test'
import { ReserveForm } from './ReserveForm.tsx'

const meta = {
  title: 'features/reserve-equipment',
  component: ReserveForm,
  args: { equipmentId: '1', members: [{ id: '1', name: '佐藤' }, { id: '2', name: '鈴木' }] },
} satisfies Meta<typeof ReserveForm>

export default meta
type Story = StoryObj<typeof meta>

/** 操作を待っている。 */
export const Ready: Story = {}

/** 選んだ人が順番待ちに加わる。 */
export const Submitted: Story = {
  parameters: { api: { 'POST /reservations': { status: 201, body: {} } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.selectOptions(canvas.getByLabelText('利用者'), '鈴木')
    await userEvent.click(canvas.getByRole('button'))
    await expect(sent).toHaveBeenCalledWith('POST /reservations', { equipmentId: '1', memberId: '2' })
  },
}

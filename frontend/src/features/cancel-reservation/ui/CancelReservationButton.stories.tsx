import type { Meta, StoryObj } from '@storybook/react-vite'
import { sent } from '#fake-api'
import { expect } from 'storybook/test'
import { CancelReservationButton } from './CancelReservationButton.tsx'

const meta = {
  title: 'features/cancel-reservation',
  component: CancelReservationButton,
  args: { id: '1' },
} satisfies Meta<typeof CancelReservationButton>

export default meta
type Story = StoryObj<typeof meta>

/** 操作を待っている。 */
export const Ready: Story = {}

/** 押すと順番待ちをやめる。 */
export const Submitted: Story = {
  parameters: { api: { 'POST /reservations/1/cancellation': { status: 204 } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.click(canvas.getByRole('button'))
    await expect(sent).toHaveBeenCalledWith('POST /reservations/1/cancellation')
  },
}

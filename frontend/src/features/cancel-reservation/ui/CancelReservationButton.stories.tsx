import type { Meta, StoryObj } from '@storybook/react-vite'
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

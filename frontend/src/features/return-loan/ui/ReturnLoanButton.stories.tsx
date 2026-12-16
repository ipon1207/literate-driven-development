import type { Meta, StoryObj } from '@storybook/react-vite'
import { sent } from '#fake-api'
import { expect } from 'storybook/test'
import { ReturnLoanButton } from './ReturnLoanButton.tsx'

const meta = {
  title: 'features/return-loan',
  component: ReturnLoanButton,
  args: { id: '1' },
} satisfies Meta<typeof ReturnLoanButton>

export default meta
type Story = StoryObj<typeof meta>

/** 操作を待っている。 */
export const Ready: Story = {}

/** 押すと返却する。 */
export const Submitted: Story = {
  parameters: { api: { 'POST /loans/1/return': { status: 200, body: {} } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.click(canvas.getByRole('button'))
    await expect(sent).toHaveBeenCalledWith('POST /loans/1/return')
  },
}

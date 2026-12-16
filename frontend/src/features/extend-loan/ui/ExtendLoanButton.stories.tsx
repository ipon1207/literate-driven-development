import type { Meta, StoryObj } from '@storybook/react-vite'
import { sent } from '#fake-api'
import { expect } from 'storybook/test'
import { ExtendLoanButton } from './ExtendLoanButton.tsx'

const meta = {
  title: 'features/extend-loan',
  component: ExtendLoanButton,
  args: { loan: { id: '1', canExtend: true } },
} satisfies Meta<typeof ExtendLoanButton>

export default meta
type Story = StoryObj<typeof meta>

/** 延長できる。 */
export const Extendable: Story = {}

/** 延長を使い切ったか、待っている人がいる。 */
export const NotExtendable: Story = {
  args: { loan: { id: '1', canExtend: false } },
  play: ({ canvas }) => expect(canvas.getByRole('button')).toBeDisabled(),
}

/** 押すと期限を延ばす。 */
export const Submitted: Story = {
  parameters: { api: { 'POST /loans/1/extension': { status: 200, body: {} } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.click(canvas.getByRole('button'))
    await expect(sent).toHaveBeenCalledWith('POST /loans/1/extension')
  },
}

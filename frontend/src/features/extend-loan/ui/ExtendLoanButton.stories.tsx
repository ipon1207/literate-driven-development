import type { Meta, StoryObj } from '@storybook/react-vite'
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
export const NotExtendable: Story = { args: { loan: { id: '1', canExtend: false } } }

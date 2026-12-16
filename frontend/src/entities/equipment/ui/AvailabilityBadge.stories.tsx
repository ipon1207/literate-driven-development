import type { Meta, StoryObj } from '@storybook/react-vite'
import { expect } from 'storybook/test'
import { AvailabilityBadge } from './AvailabilityBadge.tsx'

const meta = {
  title: 'entities/equipment/AvailabilityBadge',
  component: AvailabilityBadge,
} satisfies Meta<typeof AvailabilityBadge>

export default meta
type Story = StoryObj<typeof meta>

/** 誰でも借りられる。 */
export const Available: Story = {
  args: { availability: 'Available' },
  play: ({ canvas }) => expect(canvas.getByText('借りられます')).toHaveClass('badge--good'),
}

/** 手元にあるが、予約した人に渡すために取り置いている。 */
export const Held: Story = {
  args: { availability: 'Held' },
  play: ({ canvas }) => expect(canvas.getByText('次の人を待っています')).toHaveClass('badge--calm'),
}

/** 誰かが借りている。 */
export const OnLoan: Story = {
  args: { availability: 'OnLoan' },
  play: ({ canvas }) => expect(canvas.getByText('貸出中')).toHaveClass('badge--calm'),
}

/** 修理が終わるまで借りられない。 */
export const UnderRepair: Story = {
  args: { availability: 'UnderRepair' },
  play: ({ canvas }) => expect(canvas.getByText('修理中')).toHaveClass('badge--warn'),
}

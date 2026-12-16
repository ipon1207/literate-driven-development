import type { Meta, StoryObj } from '@storybook/react-vite'
import { AvailabilityBadge } from './AvailabilityBadge.tsx'

const meta = {
  title: 'entities/equipment/AvailabilityBadge',
  component: AvailabilityBadge,
} satisfies Meta<typeof AvailabilityBadge>

export default meta
type Story = StoryObj<typeof meta>

/** 誰でも借りられる。 */
export const Available: Story = { args: { availability: 'Available' } }

/** 手元にあるが、予約した人に渡すために取り置いている。 */
export const Held: Story = { args: { availability: 'Held' } }

/** 誰かが借りている。 */
export const OnLoan: Story = { args: { availability: 'OnLoan' } }

/** 修理が終わるまで借りられない。 */
export const UnderRepair: Story = { args: { availability: 'UnderRepair' } }

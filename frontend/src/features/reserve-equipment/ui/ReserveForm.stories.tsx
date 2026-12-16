import type { Meta, StoryObj } from '@storybook/react-vite'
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

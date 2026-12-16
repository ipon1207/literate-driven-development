import type { Meta, StoryObj } from '@storybook/react-vite'
import { BorrowForm } from './BorrowForm.tsx'

const meta = {
  title: 'features/borrow-equipment',
  component: BorrowForm,
  args: { equipmentId: '1', members: [{ id: '1', name: '佐藤' }, { id: '2', name: '鈴木' }] },
} satisfies Meta<typeof BorrowForm>

export default meta
type Story = StoryObj<typeof meta>

/** 操作を待っている。 */
export const Ready: Story = {}

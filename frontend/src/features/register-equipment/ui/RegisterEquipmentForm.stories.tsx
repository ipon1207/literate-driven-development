import type { Meta, StoryObj } from '@storybook/react-vite'
import { RegisterEquipmentForm } from './RegisterEquipmentForm.tsx'

const meta = {
  title: 'features/register-equipment',
  component: RegisterEquipmentForm,
  args: { categories: [{ id: '1', name: '映像機器' }] },
} satisfies Meta<typeof RegisterEquipmentForm>

export default meta
type Story = StoryObj<typeof meta>

/** 分類を選んで登録できる。 */
export const Ready: Story = {}

/** 分類がないので登録できない。 */
export const NoCategory: Story = { args: { categories: [] } }

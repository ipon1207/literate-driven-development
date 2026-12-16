import type { Meta, StoryObj } from '@storybook/react-vite'
import { RegisterCategoryForm } from './RegisterCategoryForm.tsx'

const meta = {
  title: 'features/register-category',
  component: RegisterCategoryForm,
} satisfies Meta<typeof RegisterCategoryForm>

export default meta
type Story = StoryObj<typeof meta>

/** 操作を待っている。 */
export const Ready: Story = {}

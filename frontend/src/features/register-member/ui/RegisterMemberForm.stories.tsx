import type { Meta, StoryObj } from '@storybook/react-vite'
import { RegisterMemberForm } from './RegisterMemberForm.tsx'

const meta = {
  title: 'features/register-member',
  component: RegisterMemberForm,
} satisfies Meta<typeof RegisterMemberForm>

export default meta
type Story = StoryObj<typeof meta>

/** 操作を待っている。 */
export const Ready: Story = {}

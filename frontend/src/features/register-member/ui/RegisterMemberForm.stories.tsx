import type { Meta, StoryObj } from '@storybook/react-vite'
import { sent } from '#fake-api'
import { expect } from 'storybook/test'
import { RegisterMemberForm } from './RegisterMemberForm.tsx'

const meta = {
  title: 'features/register-member',
  component: RegisterMemberForm,
} satisfies Meta<typeof RegisterMemberForm>

export default meta
type Story = StoryObj<typeof meta>

/** 操作を待っている。 */
export const Ready: Story = {}

/** 入力した名前で登録する。 */
export const Submitted: Story = {
  parameters: { api: { 'POST /members': { status: 201, body: {} } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.type(canvas.getByLabelText('利用者名'), '佐藤')
    await userEvent.click(canvas.getByRole('button'))
    await expect(sent).toHaveBeenCalledWith('POST /members', { name: '佐藤' })
  },
}

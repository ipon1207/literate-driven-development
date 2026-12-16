import type { Meta, StoryObj } from '@storybook/react-vite'
import { sent } from '#fake-api'
import { expect } from 'storybook/test'
import { RegisterCategoryForm } from './RegisterCategoryForm.tsx'

const meta = {
  title: 'features/register-category',
  component: RegisterCategoryForm,
} satisfies Meta<typeof RegisterCategoryForm>

export default meta
type Story = StoryObj<typeof meta>

/** 操作を待っている。 */
export const Ready: Story = {}

/** 入力した名前で登録する。 */
export const Submitted: Story = {
  parameters: { api: { 'POST /categories': { status: 201, body: {} } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.type(canvas.getByLabelText('分類名'), '映像機器')
    await userEvent.click(canvas.getByRole('button'))
    await expect(sent).toHaveBeenCalledWith('POST /categories', { name: '映像機器' })
  },
}

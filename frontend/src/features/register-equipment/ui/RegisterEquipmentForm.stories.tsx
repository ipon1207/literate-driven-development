import type { Meta, StoryObj } from '@storybook/react-vite'
import { sent } from '#fake-api'
import { expect } from 'storybook/test'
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
export const NoCategory: Story = {
  args: { categories: [] },
  play: ({ canvas }) => expect(canvas.getByRole('button')).toBeDisabled(),
}

/** 選んだ分類に登録する。 */
export const Submitted: Story = {
  parameters: { api: { 'POST /equipment': { status: 201, body: {} } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.type(canvas.getByLabelText('備品名'), 'カメラ')
    await userEvent.click(canvas.getByRole('button'))
    await expect(sent).toHaveBeenCalledWith('POST /equipment', { name: 'カメラ', categoryId: '1' })
  },
}

import type { Meta, StoryObj } from '@storybook/react-vite'
import { sent } from '#fake-api'
import { expect, waitFor } from 'storybook/test'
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

/** 選んだ人が借りる。 */
export const Submitted: Story = {
  parameters: { api: { 'POST /loans': { status: 201, body: {} } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.selectOptions(canvas.getByLabelText('利用者'), '鈴木')
    await userEvent.click(canvas.getByRole('button'))
    await expect(sent).toHaveBeenCalledWith('POST /loans', { equipmentId: '1', memberId: '2' })
  },
}

/** 誰が借りるかを選ぶまで、何も送らない。 */
export const NoMember: Story = {
  play: async ({ canvas, userEvent }) => {
    await userEvent.click(canvas.getByRole('button'))
    await expect(sent).not.toHaveBeenCalled()
  },
}

/** 応答を待つ間は、二重に送れない。 */
export const Waiting: Story = {
  parameters: { api: { 'POST /loans': 'pending' } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.selectOptions(canvas.getByLabelText('利用者'), '鈴木')
    await userEvent.click(canvas.getByRole('button'))
    await waitFor(() => expect(canvas.getByRole('button')).toBeDisabled())
  },
}

/** 断られた。サーバーの返した理由を、そのまま見せる。 */
export const Refused: Story = {
  parameters: { api: { 'POST /loans': { status: 409, body: { detail: 'この備品は貸出中です。' } } } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.selectOptions(canvas.getByLabelText('利用者'), '鈴木')
    await userEvent.click(canvas.getByRole('button'))
    await expect(await canvas.findByRole('alert')).toHaveTextContent('この備品は貸出中です。')
    await expect(canvas.getByLabelText('利用者')).toHaveValue('2')
  },
}

/** 通信が切れた。ブラウザの英語のエラーではなく、次にすることを伝える。 */
export const Offline: Story = {
  parameters: { api: { 'POST /loans': 'offline' } },
  play: async ({ canvas, userEvent }) => {
    await userEvent.selectOptions(canvas.getByLabelText('利用者'), '鈴木')
    await userEvent.click(canvas.getByRole('button'))
    await expect(await canvas.findByRole('alert')).toHaveTextContent('通信に失敗しました。時間をおいて試してください。')
  },
}

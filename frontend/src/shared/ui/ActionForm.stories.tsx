import type { Meta, StoryObj } from '@storybook/react-vite'
import { expect, fn, waitFor } from 'storybook/test'
import { ActionForm } from './ActionForm.tsx'

const meta = {
  title: 'shared/ActionForm',
  component: ActionForm,
  args: { label: '登録する', onSubmit: fn(async () => undefined), children: <input name="name" aria-label="名前" /> },
} satisfies Meta<typeof ActionForm>

export default meta
type Story = StoryObj<typeof meta>

/** 入力を待っている。 */
export const Ready: Story = {}

/** サーバーの応答を待っている。 */
export const Pending: Story = {
  args: { isPending: true },
  play: ({ canvas }) => expect(canvas.getByRole('button')).toBeDisabled(),
}

/** サーバーに断られた。理由をボタンの隣に出す。 */
export const Refused: Story = {
  args: { error: new Error('備品名を入力してください。') },
  play: ({ canvas }) => expect(canvas.getByRole('alert')).toHaveTextContent('備品名を入力してください。'),
}

/** 送信が終わると、続けて入力できるよう空に戻る。 */
export const Submitted: Story = {
  play: async ({ args, canvas, userEvent }) => {
    await userEvent.type(canvas.getByLabelText('名前'), 'カメラ')
    await userEvent.click(canvas.getByRole('button'))
    await expect(args.onSubmit).toHaveBeenCalledOnce()
    await waitFor(() => expect(canvas.getByLabelText('名前')).toHaveValue(''))
  },
}

/** 断られても、入力は消えない。直してもう一度送れる。 */
export const KeepsInput: Story = {
  args: { onSubmit: fn(() => Promise.reject(new Error('断られた'))) },
  play: async ({ args, canvas, userEvent }) => {
    await userEvent.type(canvas.getByLabelText('名前'), 'カメラ')
    await userEvent.click(canvas.getByRole('button'))
    await expect(args.onSubmit).toHaveBeenCalledOnce()
    await expect(canvas.getByLabelText('名前')).toHaveValue('カメラ')
  },
}

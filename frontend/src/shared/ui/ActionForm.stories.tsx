import type { Meta, StoryObj } from '@storybook/react-vite'
import { fn } from 'storybook/test'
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
export const Pending: Story = { args: { isPending: true } }

/** サーバーに断られた。入力した内容は消えない。 */
export const Refused: Story = { args: { error: new Error('備品名を入力してください。') } }

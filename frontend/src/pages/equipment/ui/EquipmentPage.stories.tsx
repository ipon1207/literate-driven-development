import type { Meta, StoryObj } from '@storybook/react-vite'
import { expect } from 'storybook/test'
import { EquipmentPage } from './EquipmentPage.tsx'

const meta = {
  title: 'pages/equipment',
  component: EquipmentPage,
  parameters: { queries: { member: [], equipment: [] } },
} satisfies Meta<typeof EquipmentPage>

export default meta
type Story = StoryObj<typeof meta>

/** 分類を読み込むと、備品を登録できるようになる。 */
export const Ready: Story = {
  parameters: { api: { 'GET /categories': { body: [{ id: '1', name: '映像機器' }] } } },
  play: async ({ canvas }) => {
    await expect(await canvas.findByRole('option', { name: '映像機器' })).toBeInTheDocument()
    await expect(canvas.getByRole('button', { name: '備品を登録する' })).toBeEnabled()
  },
}

/** 分類を読み込めない。登録できない理由が分かるようにする。 */
export const NoCategories: Story = {
  parameters: { api: { 'GET /categories': 'offline' } },
  play: async ({ canvas }) => expect(await canvas.findByRole('alert')).toHaveTextContent('分類を読み込めません。'),
}

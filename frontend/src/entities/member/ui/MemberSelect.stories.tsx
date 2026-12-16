import type { Meta, StoryObj } from '@storybook/react-vite'
import { MemberSelect } from './MemberSelect.tsx'

const meta = { title: 'entities/member/MemberSelect', component: MemberSelect } satisfies Meta<typeof MemberSelect>

export default meta
type Story = StoryObj<typeof meta>

/** 最初は誰も選ばれていない。別の人のまま操作するのを防ぐため。 */
export const NotSelected: Story = {
  args: { members: [{ id: '1', name: '佐藤' }, { id: '2', name: '鈴木' }] },
}

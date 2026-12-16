import type { Meta, StoryObj } from '@storybook/react-vite'
import { Badge } from './Badge.tsx'

const meta = { title: 'shared/Badge', component: Badge } satisfies Meta<typeof Badge>

export default meta
type Story = StoryObj<typeof meta>

/** 問題なく進んでいる。 */
export const Good: Story = { args: { tone: 'good', children: '貸出中' } }

/** 利用者の行動が必要。 */
export const Warn: Story = { args: { tone: 'warn', children: '期限切れ' } }

/** 終わったか、今は関係がない。 */
export const Calm: Story = { args: { tone: 'calm', children: '返却済み' } }

import { Badge, type BadgeTone } from '@/shared/ui'
import type { Loan } from '../model/loan.ts'

const LOOKS: Record<Loan['status'], { tone: BadgeTone; text: string }> = {
  Active: { tone: 'good', text: '貸出中' },
  Overdue: { tone: 'warn', text: '期限切れ' },
  Returned: { tone: 'calm', text: '返却済み' },
}

/** {@link LoanStatusBadge} の入力。 */
export interface LoanStatusBadgeProps {
  /** 貸出の状態。 */
  status: Loan['status']
}

/** 貸出の状態のラベル。 */
export function LoanStatusBadge({ status }: LoanStatusBadgeProps) {
  const { tone, text } = LOOKS[status]
  return <Badge tone={tone}>{text}</Badge>
}

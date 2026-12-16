import { Badge, type BadgeTone } from '@/shared/ui'
import type { Equipment } from '../model/equipment.ts'

const LOOKS: Record<Equipment['availability'], { tone: BadgeTone; text: string }> = {
  Available: { tone: 'good', text: '借りられます' },
  Held: { tone: 'calm', text: '次の人を待っています' },
  OnLoan: { tone: 'calm', text: '貸出中' },
  UnderRepair: { tone: 'warn', text: '修理中' },
}

/** {@link AvailabilityBadge} の入力。 */
export interface AvailabilityBadgeProps {
  /** 備品を今借りられるかどうか。 */
  availability: Equipment['availability']
}

/** 備品を今借りられるかどうかのラベル。 */
export function AvailabilityBadge({ availability }: AvailabilityBadgeProps) {
  const { tone, text } = LOOKS[availability]
  return <Badge tone={tone}>{text}</Badge>
}

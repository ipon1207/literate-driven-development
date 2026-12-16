import type { LoanStatus } from '../lending/index.ts'

const LABELS: Record<LoanStatus, string> = {
  Active: '貸出中',
  Overdue: '期限切れ',
  Returned: '返却済み',
}

/** {@link StatusBadge} の入力。 */
export interface StatusBadgeProps {
  /** 表示する状態。 */
  status: LoanStatus
}

/**
 * 貸出の状態を示す小さなラベル。
 *
 * 色だけで区別せず、必ず文字を添える。
 * 色の見え方は人によって違い、白黒で印刷されることもあるため。
 */
export function StatusBadge({ status }: StatusBadgeProps) {
  return <span className={`badge badge--${status.toLowerCase()}`}>{LABELS[status]}</span>
}

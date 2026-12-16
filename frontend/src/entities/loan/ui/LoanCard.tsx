import type { ReactNode } from 'react'
import { describeDue } from '../model/due.ts'
import type { Loan } from '../model/loan.ts'
import { LoanStatusBadge } from './LoanStatusBadge.tsx'

/** {@link LoanCard} の入力。 */
export interface LoanCardProps {
  /** 表示する貸出。 */
  loan: Loan
  /** 残り日数の基準にする日付（`YYYY-MM-DD`）。 */
  today: string
  /** 今できる操作。返却済みの貸出では表示しない。 */
  actions?: ReactNode
}

/**
 * 貸出1件の内容を示すカード。
 *
 * 延長や返却のボタンは、自分では持たずに外から受け取る。
 * カードは貸出の見せ方だけを知り、操作の種類が増えても変わらないようにするため。
 */
export function LoanCard({ loan, today, actions }: LoanCardProps) {
  return (
    <article className="card">
      <header>
        <h3>{loan.equipmentName}</h3>
        <LoanStatusBadge status={loan.status} />
      </header>
      <p>{loan.memberName}</p>
      {loan.status !== 'Returned' && (
        <>
          <p>
            <strong>{describeDue(loan, today)}</strong>（期限 {loan.dueOn}）
          </p>
          <footer>{actions}</footer>
        </>
      )}
    </article>
  )
}

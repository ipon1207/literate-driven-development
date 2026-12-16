import { describeDue, type Loan } from '../lending/index.ts'
import { StatusBadge } from './StatusBadge.tsx'

/** {@link LoanCard} の入力。 */
export interface LoanCardProps {
  /** 表示する貸出。 */
  loan: Loan
  /** 残り日数の基準にする日付（`YYYY-MM-DD`）。 */
  today: string
  /** 延長ボタンが押されたときに呼ばれる。 */
  onExtend?: (id: string) => void
  /** 返却ボタンが押されたときに呼ばれる。 */
  onReturn?: (id: string) => void
}

/**
 * 貸出1件の内容と、今できる操作を示すカード。
 *
 * 延長できないときは、ボタンを消さずに無効にする。
 * 消すと、延長という操作があること自体に気付けないため。
 * 返却済みの場合は操作がもう存在しないので、ボタンごと出さない。
 */
export function LoanCard({ loan, today, onExtend, onReturn }: LoanCardProps) {
  return (
    <article className="loan-card">
      <header>
        <h2>{loan.equipmentName}</h2>
        <StatusBadge status={loan.status} />
      </header>
      <p>{loan.borrower}</p>
      {loan.status !== 'Returned' && (
        <>
          <p>
            <strong>{describeDue(loan, today)}</strong>（期限 {loan.dueOn}）
          </p>
          <footer>
            <button type="button" disabled={!loan.canExtend} onClick={() => onExtend?.(loan.id)}>
              延長する
            </button>
            <button type="button" className="primary" onClick={() => onReturn?.(loan.id)}>
              返却する
            </button>
          </footer>
        </>
      )}
    </article>
  )
}

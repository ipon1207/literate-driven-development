import { QueryView } from '@/shared/ui'
import { useOverview } from '../api/queries.ts'

/**
 * 全体の件数。
 *
 * 期限切れだけを強調する。ほかの件数は多くても問題ではないため。
 */
export function OverviewPanel() {
  return (
    <QueryView query={useOverview()}>
      {({ equipment, onLoan, overdue, waiting, underRepair }) => (
        <dl className="counts">
          <div>
            <dt>備品</dt>
            <dd>{equipment}</dd>
          </div>
          <div>
            <dt>貸出中</dt>
            <dd>{onLoan}</dd>
          </div>
          <div className={overdue > 0 ? 'alert' : undefined}>
            <dt>期限切れ</dt>
            <dd>{overdue}</dd>
          </div>
          <div>
            <dt>予約待ち</dt>
            <dd>{waiting}</dd>
          </div>
          <div>
            <dt>修理中</dt>
            <dd>{underRepair}</dd>
          </div>
        </dl>
      )}
    </QueryView>
  )
}

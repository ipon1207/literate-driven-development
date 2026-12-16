import { http, unwrap, useCommand } from '@/shared/api'
import { ActionForm } from '@/shared/ui'
import type { Loan } from '@/entities/loan'

/** {@link ExtendLoanButton} の入力。 */
export interface ExtendLoanButtonProps {
  /** 延長する貸出。 */
  loan: Pick<Loan, 'id' | 'canExtend'>
}

/**
 * 返却期限を延ばすボタン。
 *
 * 延長できないときは、ボタンを消さずに無効にする。
 * 消すと、延長という操作があること自体に気付けないため。
 */
export function ExtendLoanButton({ loan }: ExtendLoanButtonProps) {
  const command = useCommand((_: void) =>
    unwrap(http.POST('/loans/{id}/extension', { params: { path: { id: loan.id } } })),
  )
  return (
    <ActionForm label="延長する" onSubmit={() => command.mutateAsync()} isPending={command.isPending} error={command.error} disabled={!loan.canExtend} />
  )
}

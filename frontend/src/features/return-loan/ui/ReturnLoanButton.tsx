import { http, unwrap, useCommand } from '@/shared/api'
import { ActionForm } from '@/shared/ui'

/** {@link ReturnLoanButton} の入力。 */
export interface ReturnLoanButtonProps {
  /** 返却する貸出の識別子。 */
  id: string
}

/**
 * 備品を返すボタン。
 */
export function ReturnLoanButton({ id }: ReturnLoanButtonProps) {
  const command = useCommand((_: void) =>
    unwrap(http.POST('/loans/{id}/return', { params: { path: { id } } })),
  )
  return (
    <ActionForm label="返却する" onSubmit={() => command.mutateAsync()} isPending={command.isPending} error={command.error} />
  )
}

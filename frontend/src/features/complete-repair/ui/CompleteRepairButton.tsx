import { http, unwrap, useCommand } from '@/shared/api'
import { ActionForm } from '@/shared/ui'

/** {@link CompleteRepairButton} の入力。 */
export interface CompleteRepairButtonProps {
  /** 終える修理の識別子。 */
  id: string
}

/**
 * 修理が終わった備品を、貸し出せる状態に戻すボタン。
 */
export function CompleteRepairButton({ id }: CompleteRepairButtonProps) {
  const command = useCommand((_: void) =>
    unwrap(http.POST('/repairs/{id}/completion', { params: { path: { id } } })),
  )
  return (
    <ActionForm label="修理を終える" onSubmit={() => command.mutateAsync()} isPending={command.isPending} error={command.error} />
  )
}

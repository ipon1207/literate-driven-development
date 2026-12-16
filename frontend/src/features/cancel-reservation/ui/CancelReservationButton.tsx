import { http, unwrap, useCommand } from '@/shared/api'
import { ActionForm } from '@/shared/ui'

/** {@link CancelReservationButton} の入力。 */
export interface CancelReservationButtonProps {
  /** 取り消す予約の識別子。 */
  id: string
}

/**
 * 順番待ちをやめるボタン。
 */
export function CancelReservationButton({ id }: CancelReservationButtonProps) {
  const command = useCommand((_: void) =>
    unwrap(http.POST('/reservations/{id}/cancellation', { params: { path: { id } } })),
  )
  return (
    <ActionForm label="予約を取り消す" onSubmit={() => command.mutateAsync()} isPending={command.isPending} error={command.error} />
  )
}

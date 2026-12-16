import { http, unwrap, useCommand } from '@/shared/api'
import { ActionForm } from '@/shared/ui'
import { type Member, MemberSelect } from '@/entities/member'

/** {@link ReserveForm} の入力。 */
export interface ReserveFormProps {
  /** 対象の備品の識別子。 */
  equipmentId: string
  /** 選べる利用者。 */
  members: Member[]
}

/**
 * 誰が待つかを選んで、順番待ちに加わる欄。
 */
export function ReserveForm({ equipmentId, members }: ReserveFormProps) {
  const command = useCommand(({ memberId }: { memberId: string }) =>
    unwrap(http.POST('/reservations', { body: { equipmentId, memberId } })),
  )
  return (
    <ActionForm label="予約する" onSubmit={(field) => command.mutateAsync({ memberId: field('memberId') })} isPending={command.isPending} error={command.error}>
      <MemberSelect members={members} />
    </ActionForm>
  )
}

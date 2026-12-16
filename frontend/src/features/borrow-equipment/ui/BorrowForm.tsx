import { http, unwrap, useCommand } from '@/shared/api'
import { ActionForm } from '@/shared/ui'
import { type Member, MemberSelect } from '@/entities/member'

/** {@link BorrowForm} の入力。 */
export interface BorrowFormProps {
  /** 対象の備品の識別子。 */
  equipmentId: string
  /** 選べる利用者。 */
  members: Member[]
}

/**
 * 誰が借りるかを選んで、備品を借りる欄。
 *
 * 借りられるかどうかは、ここでは判断しない。断られたら、サーバーが返した理由をそのまま見せる。
 */
export function BorrowForm({ equipmentId, members }: BorrowFormProps) {
  const command = useCommand(({ memberId }: { memberId: string }) =>
    unwrap(http.POST('/loans', { body: { equipmentId, memberId } })),
  )
  return (
    <ActionForm label="借りる" onSubmit={(field) => command.mutateAsync({ memberId: field('memberId') })} isPending={command.isPending} error={command.error}>
      <MemberSelect members={members} />
    </ActionForm>
  )
}

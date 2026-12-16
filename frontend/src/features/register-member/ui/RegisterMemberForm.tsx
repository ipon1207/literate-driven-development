import { http, unwrap, useCommand } from '@/shared/api'
import { ActionForm } from '@/shared/ui'

/**
 * 新しい利用者を登録する欄。
 */
export function RegisterMemberForm() {
  const command = useCommand(({ name }: { name: string }) =>
    unwrap(http.POST('/members', { body: { name } })),
  )
  return (
    <ActionForm label="利用者を登録する" onSubmit={(field) => command.mutateAsync({ name: field('name') })} isPending={command.isPending} error={command.error}>
      <input name="name" aria-label="利用者名" placeholder="利用者名" required />
    </ActionForm>
  )
}

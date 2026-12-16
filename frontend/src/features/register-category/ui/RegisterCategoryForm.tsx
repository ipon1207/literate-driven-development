import { http, unwrap, useCommand } from '@/shared/api'
import { ActionForm } from '@/shared/ui'

/**
 * 新しい分類を登録する欄。
 */
export function RegisterCategoryForm() {
  const command = useCommand(({ name }: { name: string }) =>
    unwrap(http.POST('/categories', { body: { name } })),
  )
  return (
    <ActionForm label="分類を登録する" onSubmit={(field) => command.mutateAsync({ name: field('name') })} isPending={command.isPending} error={command.error}>
      <input name="name" aria-label="分類名" placeholder="分類名" required />
    </ActionForm>
  )
}

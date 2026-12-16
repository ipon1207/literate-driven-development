import { http, unwrap, useCommand } from '@/shared/api'
import { ActionForm } from '@/shared/ui'
import type { Category } from '@/entities/category'

/** {@link RegisterEquipmentForm} の入力。 */
export interface RegisterEquipmentFormProps {
  /** 選べる分類。 */
  categories: Category[]
}

/**
 * 新しい備品を登録する欄。
 *
 * 分類が1つもないうちは登録できない。先に分類を作ってもらう。
 */
export function RegisterEquipmentForm({ categories }: RegisterEquipmentFormProps) {
  const command = useCommand(({ name, categoryId }: { name: string; categoryId: string }) =>
    unwrap(http.POST('/equipment', { body: { name, categoryId } })),
  )
  return (
    <ActionForm label="備品を登録する" onSubmit={(field) => command.mutateAsync({ name: field('name'), categoryId: field('categoryId') })} isPending={command.isPending} error={command.error} disabled={categories.length === 0}>
      <input name="name" aria-label="備品名" placeholder="備品名" required />
      <select name="categoryId" aria-label="分類" required>
        {categories.map((category) => (
          <option key={category.id} value={category.id}>
            {category.name}
          </option>
        ))}
      </select>
    </ActionForm>
  )
}

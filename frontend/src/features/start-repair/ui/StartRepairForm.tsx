import { http, unwrap, useCommand } from '@/shared/api'
import { ActionForm } from '@/shared/ui'

/** {@link StartRepairForm} の入力。 */
export interface StartRepairFormProps {
  /** 対象の備品の識別子。 */
  equipmentId: string
}

/**
 * 症状を書いて、備品を修理に出す欄。
 */
export function StartRepairForm({ equipmentId }: StartRepairFormProps) {
  const command = useCommand(({ symptom }: { symptom: string }) =>
    unwrap(http.POST('/repairs', { body: { equipmentId, symptom } })),
  )
  return (
    <ActionForm label="修理に出す" onSubmit={(field) => command.mutateAsync({ symptom: field('symptom') })} isPending={command.isPending} error={command.error}>
      <input name="symptom" aria-label="症状" placeholder="症状" required />
    </ActionForm>
  )
}

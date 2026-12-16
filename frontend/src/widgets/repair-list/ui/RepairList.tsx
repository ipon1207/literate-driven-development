import { useRepairs } from '@/entities/repair'
import { CompleteRepairButton } from '@/features/complete-repair'
import { QueryView } from '@/shared/ui'

/** 修理中の備品の一覧。長く戻っていない物から順に並ぶ。 */
export function RepairList() {
  return (
    <QueryView query={useRepairs()}>
      {(repairs) =>
        repairs.length === 0 ? (
          <p>修理中の備品はありません。</p>
        ) : (
          <ul className="rows">
            {repairs.map(({ id, equipmentName, symptom, startedOn }) => (
              <li key={id}>
                {equipmentName}：{symptom}（{startedOn} から）
                <CompleteRepairButton id={id} />
              </li>
            ))}
          </ul>
        )
      }
    </QueryView>
  )
}

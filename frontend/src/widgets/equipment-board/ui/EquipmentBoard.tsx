import { AvailabilityBadge, useEquipment } from '@/entities/equipment'
import { useMembers } from '@/entities/member'
import { BorrowForm } from '@/features/borrow-equipment'
import { ReserveForm } from '@/features/reserve-equipment'
import { StartRepairForm } from '@/features/start-repair'
import { QueryView } from '@/shared/ui'

/**
 * 備品の一覧と、それぞれの備品でできる操作。
 *
 * 取り置き中の備品には、借りる欄と予約の欄の両方を出す。
 * 先頭で待っている人は借りに来ていて、ほかの人はこれから並ぶため。
 */
export function EquipmentBoard() {
  const members = useMembers()
  return (
    <>
      {members.error && <p role="alert">利用者を読み込めません。{members.error.message}</p>}
      <QueryView query={useEquipment()}>
        {(equipment) =>
          equipment.length === 0 ? (
            <p>備品はまだありません。</p>
          ) : (
            equipment.map(({ id, name, categoryName, availability, waitingCount }) => (
              <article className="card" key={id}>
                <header>
                  <h2>{name}</h2>
                  <AvailabilityBadge availability={availability} />
                </header>
                <p>
                  {categoryName}
                  {waitingCount > 0 && `（${waitingCount}人が待っています）`}
                </p>
                <footer>
                  {(availability === 'Available' || availability === 'Held') && (
                    <BorrowForm equipmentId={id} members={members.data ?? []} />
                  )}
                  {availability !== 'Available' && <ReserveForm equipmentId={id} members={members.data ?? []} />}
                  {(availability === 'Available' || availability === 'Held') && <StartRepairForm equipmentId={id} />}
                </footer>
              </article>
            ))
          )
        }
      </QueryView>
    </>
  )
}

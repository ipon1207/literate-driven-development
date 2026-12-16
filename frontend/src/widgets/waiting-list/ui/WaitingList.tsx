import { useReservations } from '@/entities/reservation'
import { CancelReservationButton } from '@/features/cancel-reservation'
import { QueryView } from '@/shared/ui'

/** 順番を待っている人の一覧。上にいる人から順に借りられる。 */
export function WaitingList() {
  return (
    <QueryView query={useReservations()}>
      {(reservations) =>
        reservations.length === 0 ? (
          <p>待っている人はいません。</p>
        ) : (
          <ul className="rows">
            {reservations.map(({ id, equipmentName, memberName }) => (
              <li key={id}>
                {equipmentName}：{memberName}
                <CancelReservationButton id={id} />
              </li>
            ))}
          </ul>
        )
      }
    </QueryView>
  )
}

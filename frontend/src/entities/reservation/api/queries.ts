import { useQuery } from '@tanstack/react-query'
import { http, unwrap } from '@/shared/api'

/**
 * 待っている予約を、先に予約した順に読み込む。
 *
 * @returns 読み込みの状態と、届いた一覧
 */
export function useReservations() {
  return useQuery({ queryKey: ['reservation'], queryFn: () => unwrap(http.GET('/reservations')) })
}

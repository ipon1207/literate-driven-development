import { useQuery } from '@tanstack/react-query'
import { http, unwrap } from '@/shared/api'

/**
 * 修理中の記録を、古い順に読み込む。
 *
 * @returns 読み込みの状態と、届いた一覧
 */
export function useRepairs() {
  return useQuery({ queryKey: ['repair'], queryFn: () => unwrap(http.GET('/repairs')) })
}

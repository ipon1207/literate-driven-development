import { useQuery } from '@tanstack/react-query'
import { http, unwrap } from '@/shared/api'

/**
 * すべての貸出を、返却期限の近い順に読み込む。
 *
 * @returns 読み込みの状態と、届いた一覧
 */
export function useLoans() {
  return useQuery({ queryKey: ['loan'], queryFn: () => unwrap(http.GET('/loans')) })
}

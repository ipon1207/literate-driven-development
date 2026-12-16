import { useQuery } from '@tanstack/react-query'
import { http, unwrap } from '@/shared/api'

/**
 * すべての利用者を、名前順に読み込む。
 *
 * @returns 読み込みの状態と、届いた一覧
 */
export function useMembers() {
  return useQuery({ queryKey: ['member'], queryFn: () => unwrap(http.GET('/members')) })
}

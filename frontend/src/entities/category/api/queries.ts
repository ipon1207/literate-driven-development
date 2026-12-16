import { useQuery } from '@tanstack/react-query'
import { http, unwrap } from '@/shared/api'

/**
 * すべての分類を、名前順に読み込む。
 *
 * @returns 読み込みの状態と、届いた一覧
 */
export function useCategories() {
  return useQuery({ queryKey: ['category'], queryFn: () => unwrap(http.GET('/categories')) })
}

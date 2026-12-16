import { useQuery } from '@tanstack/react-query'
import { http, unwrap } from '@/shared/api'

/** 全体の件数を読み込む。 */
export function useOverview() {
  return useQuery({ queryKey: ['overview'], queryFn: () => unwrap(http.GET('/overview')) })
}

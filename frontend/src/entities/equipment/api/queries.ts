import { useQuery } from '@tanstack/react-query'
import { http, unwrap } from '@/shared/api'

/**
 * すべての備品を、名前順に読み込む。
 *
 * @returns 読み込みの状態と、届いた一覧
 */
export function useEquipment() {
  return useQuery({ queryKey: ['equipment'], queryFn: () => unwrap(http.GET('/equipment')) })
}

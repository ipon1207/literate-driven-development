import type { Schemas } from '@/shared/api'

type RepairResponse = Schemas['RepairResponse']

/** 修理中の記録1件。 */
export interface Repair extends RepairResponse {}

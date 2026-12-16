import type { Schemas } from '@/shared/api'

type EquipmentResponse = Schemas['EquipmentResponse']

/** 備品1点。 */
export interface Equipment extends EquipmentResponse {}

import type { Schemas } from '@/shared/api'

type ReservationResponse = Schemas['ReservationResponse']

/** 待っている予約1件。 */
export interface Reservation extends ReservationResponse {}

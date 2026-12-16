import type { Schemas } from '@/shared/api'

type MemberResponse = Schemas['MemberResponse']

/** 利用者1人。 */
export interface Member extends MemberResponse {}

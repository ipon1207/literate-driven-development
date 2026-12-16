import type { Schemas } from '@/shared/api'

type CategoryResponse = Schemas['CategoryResponse']

/** 備品の分類1つ。 */
export interface Category extends CategoryResponse {}

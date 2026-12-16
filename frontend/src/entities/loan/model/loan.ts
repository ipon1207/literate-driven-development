import type { Schemas } from '@/shared/api'

type LoanResponse = Schemas['LoanResponse']

/** サーバーから受け取る貸出1件。 */
export interface Loan extends LoanResponse {}

import { LoanCard, useLoans } from '@/entities/loan'
import { ExtendLoanButton } from '@/features/extend-loan'
import { ReturnLoanButton } from '@/features/return-loan'
import { localToday } from '@/shared/lib'
import { QueryView } from '@/shared/ui'

/** 貸出の一覧と、それぞれの貸出でできる操作。 */
export function LoanBoard() {
  return (
    <QueryView query={useLoans()}>
      {(loans) =>
        loans.length === 0 ? (
          <p>貸出はまだありません。</p>
        ) : (
          loans.map((loan) => (
            <LoanCard
              key={loan.id}
              loan={loan}
              today={localToday()}
              actions={
                <>
                  <ExtendLoanButton loan={loan} />
                  <ReturnLoanButton id={loan.id} />
                </>
              }
            />
          ))
        )
      }
    </QueryView>
  )
}

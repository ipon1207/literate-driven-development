import { LoanBoard } from '@/widgets/loan-board'

/** 貸出を確かめ、延長や返却をするページ。 */
export function LoansPage() {
  return (
    <>
      <h1>貸出</h1>
      <LoanBoard />
    </>
  )
}

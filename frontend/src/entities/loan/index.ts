/**
 * 借りてから返すまでの記録。
 *
 * 延長できるかといった業務ルールはここに書かない。
 * 判定はサーバーが行い、結果だけを {@link Loan} として受け取る。
 * 両方に書くと、規程が変わったときに片方だけ直す事故が起きるため。
 *
 * @packageDocumentation
 */
export { useLoans } from './api/queries.ts'
export type { Loan } from './model/loan.ts'
export { daysUntil, describeDue } from './model/due.ts'
export { LoanCard, type LoanCardProps } from './ui/LoanCard.tsx'
export { LoanStatusBadge, type LoanStatusBadgeProps } from './ui/LoanStatusBadge.tsx'

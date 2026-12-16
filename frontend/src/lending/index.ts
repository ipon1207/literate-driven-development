/**
 * 貸出を画面に見せるための言葉と計算。
 *
 * 貸出できるか、延長できるかといった業務ルールはここに書かない。
 * 判定はサーバーが行い、結果だけを {@link Loan} として受け取る。
 * 両方に書くと、規程が変わったときに片方だけ直す事故が起きるため。
 *
 * まず {@link describeDue} を読むと、この層の役割が分かる。
 *
 * @module 貸出の表示
 */
export type { Equipment, Loan, LoanStatus } from './loan.ts'
export { daysUntil, describeDue } from './due.ts'

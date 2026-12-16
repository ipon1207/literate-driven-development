import type { Loan } from './loan.ts'

const DAY_MS = 24 * 60 * 60 * 1000

/**
 * 返却期限までの残り日数を数える。
 *
 * 日付はどちらも UTC の0時として扱う。
 * 現地時刻で引き算すると、夏時間の切り替え日に1日が23時間になり、
 * 日数がずれる地域があるため。
 *
 * @param dueOn - 返却期限（`YYYY-MM-DD`）
 * @param today - 基準にする日付（`YYYY-MM-DD`）
 * @returns 残り日数。当日は0、期限を過ぎていれば負の数
 *
 * @example
 * {@includeCode ./due.test.ts#daysUntil}
 *
 * @category 計算
 */
export function daysUntil(dueOn: string, today: string): number {
  return Math.round((Date.parse(dueOn) - Date.parse(today)) / DAY_MS)
}

/**
 * 返却期限を、利用者が次の行動を決められる言葉にする。
 *
 * 日付だけを見せると、利用者が頭の中で引き算をすることになる。
 * 急ぐ必要があるかどうかを先に伝える。
 *
 * 期限切れかどうかは日付から計算し直さず、サーバーの `status` に従う。
 * 利用者の端末の時計がずれていても、表示と延長の可否が食い違わないようにするため。
 *
 * @param loan - 表示する貸出
 * @param today - 基準にする日付（`YYYY-MM-DD`）
 * @returns 画面に出す短い文
 *
 * @example
 * {@includeCode ./due.test.ts#describeDue}
 *
 * @category 表示
 */
export function describeDue(loan: Pick<Loan, 'dueOn' | 'status'>, today: string): string {
  const days = daysUntil(loan.dueOn, today)
  switch (loan.status) {
    case 'Returned':
      return '返却済み'
    case 'Overdue':
      return `${Math.max(1, -days)}日超過`
    case 'Active':
      return days <= 0 ? '今日が返却期限' : `あと${days}日`
  }
}

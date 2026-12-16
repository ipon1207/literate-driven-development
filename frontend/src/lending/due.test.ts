import { expect, test } from 'vitest'
import { daysUntil, describeDue } from './due.ts'

test('残り日数を数える', () => {
  // #region daysUntil
  expect(daysUntil('2026-04-15', '2026-04-12')).toBe(3)
  expect(daysUntil('2026-04-15', '2026-04-15')).toBe(0)
  expect(daysUntil('2026-04-15', '2026-04-17')).toBe(-2)
  // #endregion daysUntil
})

test('期限を言葉にする', () => {
  // #region describeDue
  const dueOn = '2026-04-15'
  expect(describeDue({ dueOn, status: 'Active' }, '2026-04-12')).toBe('あと3日')
  expect(describeDue({ dueOn, status: 'Active' }, '2026-04-15')).toBe('今日が返却期限')
  expect(describeDue({ dueOn, status: 'Overdue' }, '2026-04-17')).toBe('2日超過')
  expect(describeDue({ dueOn, status: 'Returned' }, '2026-04-17')).toBe('返却済み')
  // #endregion describeDue
})

test('端末の時計がずれていてもサーバーの状態に従う', () => {
  expect(describeDue({ dueOn: '2026-04-15', status: 'Overdue' }, '2026-04-14')).toBe('1日超過')
  expect(describeDue({ dueOn: '2026-04-15', status: 'Active' }, '2026-04-16')).toBe('今日が返却期限')
})

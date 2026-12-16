import fc from 'fast-check'
import { expect, test } from 'vitest'
import { daysUntil, describeDue } from './due.ts'

const dates = fc
  .date({ min: new Date('2000-01-01'), max: new Date('2099-12-31'), noInvalidDate: true })
  .map((date) => date.toISOString().slice(0, 10))

/** 1日ずつ暦を進めて作る、引き算に頼らない手本。 */
function addDays(date: string, days: number) {
  const [year = 0, month = 1, day = 1] = date.split('-').map(Number)
  return new Date(Date.UTC(year, month - 1, day + days)).toISOString().slice(0, 10)
}

test('何日進めても、残り日数はちょうどその日数になる', () => {
  fc.assert(
    fc.property(dates, fc.integer({ min: -1000, max: 1000 }), (today, days) => {
      expect(daysUntil(addDays(today, days), today)).toBe(days)
    }),
  )
})

test('時計がどれだけずれていても、0日や負の日数を見せない', () => {
  fc.assert(
    fc.property(dates, dates, fc.constantFrom('Active', 'Overdue', 'Returned'), (dueOn, today, status) => {
      expect(describeDue({ dueOn, status }, today)).toMatch(/^(あと[1-9]\d*日|今日が返却期限|[1-9]\d*日超過|返却済み)$/)
    }),
  )
})

import { afterEach, expect, test, vi } from 'vitest'
import { localToday } from './date.ts'

afterEach(() => {
  vi.useRealTimers()
  vi.unstubAllEnvs()
})

test('日付は UTC ではなく、端末のある地域で数える', () => {
  // ミューテーションテストの実行中は切り替えが効かないので、どの地域でも成り立つように日時も現地で作る
  vi.stubEnv('TZ', 'Asia/Tokyo')
  vi.setSystemTime(new Date(2026, 3, 1, 0, 30))
  expect(localToday()).toBe('2026-04-01')
})

import { afterEach, expect, test, vi } from 'vitest'
import { localToday } from './date.ts'

afterEach(() => {
  vi.useRealTimers()
  vi.unstubAllEnvs()
})

test('日付は UTC ではなく、端末のある地域で数える', () => {
  vi.stubEnv('TZ', 'Asia/Tokyo')
  vi.setSystemTime('2026-04-01T00:30:00+09:00')
  expect(localToday()).toBe('2026-04-01')
})

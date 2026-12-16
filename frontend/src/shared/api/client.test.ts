import fc from 'fast-check'
import { expect, test } from 'vitest'
import { ApiError, unwrap } from './client.ts'

const failures = fc.integer({ min: 400, max: 599 }).map((status) => new Response(null, { status }))

const failureOf = (call: Parameters<typeof unwrap>[0]) => unwrap(call).then(() => undefined, (error: unknown) => error)

test('サーバーがどんな失敗を返しても、読める理由になる', async () => {
  // 途中の中継サーバーが返す HTML や、形の違う JSON も届きうる
  const bodies = fc.oneof(fc.anything(), fc.record({ detail: fc.oneof(fc.anything(), fc.constantFrom('', ' ')) }))
  await fc.assert(
    fc.asyncProperty(failures, bodies, async (response, error) => {
      const failure = await failureOf(Promise.resolve({ error, response }))
      expect(failure).toBeInstanceOf(ApiError)
      expect((failure as ApiError).message.trim()).not.toBe('')
      expect((failure as ApiError).message).not.toContain('[object')
    }),
  )
})

test('サーバーの書いた理由は、言い換えずに見せる', async () => {
  await fc.assert(
    fc.asyncProperty(failures, fc.string({ minLength: 1 }).filter((text) => text.trim() !== ''), async (response, detail) => {
      expect(await failureOf(Promise.resolve({ error: { detail }, response }))).toMatchObject({ message: detail })
    }),
  )
})

test('通信の失敗は、調べられるよう元の原因を残す', async () => {
  const cause = new TypeError('Failed to fetch')
  expect(await failureOf(Promise.reject(cause))).toMatchObject({ cause })
})

test('成功したら中身をそのまま返す', async () => {
  expect(await unwrap(Promise.resolve({ data: [1], response: new Response() }))).toEqual([1])
})

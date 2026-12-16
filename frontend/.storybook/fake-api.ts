import { fn } from 'storybook/test'

/** サーバーの代わりに返す応答。`offline` は通信の失敗、`pending` は返ってこない状態。 */
type FakeResponse = { status?: number; body?: unknown } | 'offline' | 'pending'

/** `POST /loans` のような呼び出しごとの応答。 */
export type FakeApi = Record<string, FakeResponse>

/** 画面が送った内容。見本の中で、正しく送れたかを確かめるために使う。 */
export const sent = fn<(call: string, body?: unknown) => void>().mockName('API')

/**
 * サーバーへの通信を、見本に書かれた応答へ差し替える。
 *
 * 書かれていない通信は失敗にする。画面が想定外の通信をしたときに気付けるようにするため。
 */
export function installFakeApi(api: FakeApi) {
  const original = globalThis.fetch
  sent.mockClear()
  globalThis.fetch = async (input, init) => {
    const request = new Request(input, init)
    const call = `${request.method} ${new URL(request.url).pathname}`
    const text = await request.text()
    if (request.method !== 'GET') sent(call, ...(text ? [JSON.parse(text)] : []))
    const response = api[call]
    if (!response) throw new Error(`見本に応答が書かれていない通信です: ${call}`)
    if (response === 'offline') throw new TypeError('Failed to fetch')
    if (response === 'pending') return new Promise(() => {})
    const { status = 200, body } = response
    return body === undefined ? new Response(null, { status }) : Response.json(body, { status })
  }
  return () => {
    globalThis.fetch = original
  }
}

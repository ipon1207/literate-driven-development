import createClient from 'openapi-fetch'
import type { paths } from './schema.gen.ts'

/**
 * サーバーの API を、型付きで呼び出す。
 *
 * 使える URL と入出力の型は C# から生成したもの。
 * URL は文字列のまま書く。どの画面がどの操作を使うかを、リファレンスの生成時に読み取るため。
 */
export const http = createClient<paths>({
  baseUrl: globalThis.location?.origin,
  // 呼び出すたびに探す。見本とテストで、通信を差し替えられるようにするため
  fetch: (request) => globalThis.fetch(request),
})

/**
 * API が操作を受け付けなかったことを表す。
 *
 * `message` は利用者にそのまま見せられる文にしてある。
 * 画面ごとに言い換えると、断られた理由の説明がばらつくため。
 */
export class ApiError extends Error {}

const UNREACHABLE = '通信に失敗しました。時間をおいて試してください。'

/**
 * 応答から中身を取り出す。失敗していれば理由を投げる。
 *
 * @param call - {@link http} の呼び出し
 * @returns 応答の中身。中身のない応答なら `undefined`
 * @throws {@link ApiError} サーバーが操作を断ったか、応答を返せなかった場合
 */
export async function unwrap<T>(
  call: Promise<{ data?: T; error?: unknown; response: Response }>,
): Promise<T> {
  const { data, error, response } = await call.catch((cause: unknown) => {
    // ブラウザの出す理由は英語で、利用者が次にすることも分からない
    throw new ApiError(UNREACHABLE, { cause })
  })
  if (response.ok) return data as T
  // 途中のサーバーが、約束と違う形のエラーを返すこともある
  const detail = (error as { detail?: unknown } | undefined)?.detail
  throw new ApiError(typeof detail === 'string' && detail.trim() ? detail : UNREACHABLE)
}

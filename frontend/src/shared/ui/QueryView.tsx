import type { ReactNode } from 'react'

/** {@link QueryView} の入力。 */
export interface QueryViewProps<T> {
  /** 読み込みの状態。 */
  query: { data?: T; error: Error | null }
  /** 読み込んだ内容の表示。 */
  children: (data: T) => ReactNode
}

/**
 * 読み込み中と失敗の表示を引き受け、内容があるときだけ中身を出す。
 *
 * 取り直しに失敗しても、前に読み込んだ内容は残す。
 * 通信が一瞬途切れただけで、見ていた一覧が消えるのを防ぐため。
 */
export function QueryView<T>({ query, children }: QueryViewProps<T>) {
  return (
    <>
      {query.error && <p role="alert">{query.error.message}</p>}
      {query.data !== undefined ? children(query.data) : !query.error && <p>読み込み中</p>}
    </>
  )
}

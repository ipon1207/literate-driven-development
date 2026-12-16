import { useMutation, useQueryClient } from '@tanstack/react-query'

/**
 * サーバーの状態を変える操作を、画面から使えるようにする。
 *
 * 成功したら、読み込み済みのデータをすべて取り直す。
 * 貸出1つで備品、予約、概要の表示も変わるので、影響する範囲を操作ごとに書くと漏れるため。
 *
 * @param run - サーバーを呼び出す処理
 * @returns 実行する関数と、実行中かどうか、失敗の理由
 */
export function useCommand<Input>(run: (input: Input) => Promise<unknown>) {
  const queries = useQueryClient()
  return useMutation({ mutationFn: run, onSuccess: () => queries.invalidateQueries() })
}

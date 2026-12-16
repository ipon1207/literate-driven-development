import type { FormEvent, ReactNode } from 'react'

/** {@link ActionForm} の入力。 */
export interface ActionFormProps {
  /** ボタンに出す、操作の名前。 */
  label: string
  /** 送信されたときに呼ばれる。`field` に入力欄の名前を渡すと値が返る。成功したら入力欄を空に戻す。 */
  onSubmit: (field: (name: string) => string) => Promise<unknown>
  /** 実行中かどうか。二重に送らないよう、ボタンを無効にする。 */
  isPending?: boolean
  /** 失敗の理由。 */
  error?: Error | null
  /** 操作を選べないときに真にする。 */
  disabled?: boolean
  /** 入力欄。 */
  children?: ReactNode
}

/**
 * 入力欄と実行ボタンが1つになったフォーム。
 *
 * 失敗の理由は、画面の上ではなくボタンのすぐ隣に出す。
 * 一覧に同じ操作が並ぶので、どれが断られたのかを見失わないようにするため。
 */
export function ActionForm({ label, onSubmit, isPending, error, disabled, children }: ActionFormProps) {
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = event.currentTarget
    const values = new FormData(form)
    // 失敗は error として表示されるので、ここでは入力を残すだけでよい
    await onSubmit((name) => String(values.get(name) ?? '')).then(
      () => form.reset(),
      () => undefined,
    )
  }

  return (
    <form className="action" onSubmit={submit}>
      {children}
      <button disabled={disabled || isPending}>{label}</button>
      {error && <span role="alert">{error.message}</span>}
    </form>
  )
}

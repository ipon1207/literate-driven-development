import type { ReactNode } from 'react'

/** ラベルの色合い。 */
export type BadgeTone = 'good' | 'warn' | 'calm'

/** {@link Badge} の入力。 */
export interface BadgeProps {
  /** 色合い。`warn` は利用者の行動が必要なときだけ使う。 */
  tone: BadgeTone
  /** 表示する文字。 */
  children: ReactNode
}

/**
 * 状態を示す小さなラベル。
 *
 * 色だけで区別せず、必ず文字を添える。
 * 色の見え方は人によって違い、白黒で印刷されることもあるため。
 */
export function Badge({ tone, children }: BadgeProps) {
  return <span className={`badge badge--${tone}`}>{children}</span>
}

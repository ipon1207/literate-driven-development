/**
 * 貸出 API の呼び出し口。
 *
 * 画面は通信の詳細を知らず、ここにある関数だけを呼ぶ。
 * 業務ルールで断られたときは、サーバーが書いた理由を {@link LendingError} で受け取る。
 *
 * @module API 呼び出し
 */
import createClient from 'openapi-fetch'
import type { Equipment, Loan } from '../lending/index.ts'
import type { paths } from './schema.gen.ts'

const http = createClient<paths>({ baseUrl: '/' })

/**
 * API が操作を受け付けなかったことを表す。
 *
 * `message` は利用者にそのまま見せられる文にしてある。
 * 画面ごとに言い換えると、断られた理由の説明がばらつくため。
 */
export class LendingError extends Error {}

/**
 * 貸出を返却期限の近い順に取得する。
 *
 * @returns 返却済みも含むすべての貸出
 * @throws {@link LendingError} サーバーが応答を返せなかった場合
 */
export async function listLoans(): Promise<Loan[]> {
  const { data } = await http.GET('/loans')
  return data ?? fail()
}

/**
 * 備品を名前順に取得する。
 *
 * @returns 貸出中も含むすべての備品
 * @throws {@link LendingError} サーバーが応答を返せなかった場合
 */
export async function listEquipment(): Promise<Equipment[]> {
  const { data } = await http.GET('/equipment')
  return data ?? fail()
}

/**
 * 備品を登録する。
 *
 * @param name - 備品の名前
 * @returns 登録された備品
 * @throws {@link LendingError} 名前が空か長すぎる場合
 */
export async function registerEquipment(name: string): Promise<Equipment> {
  const { data, error } = await http.POST('/equipment', { body: { name } })
  return data ?? fail(error)
}

/**
 * 備品を借りる。
 *
 * @param equipmentId - 借りる備品の識別子
 * @param borrower - 借りる人の名前
 * @returns 作成された貸出
 * @throws {@link LendingError} 業務ルールにより借りられない場合
 */
export async function borrowEquipment(equipmentId: string, borrower: string): Promise<Loan> {
  const { data, error } = await http.POST('/loans', { body: { equipmentId, borrower } })
  return data ?? fail(error)
}

/**
 * 返却期限を延長する。
 *
 * @param id - 延長する貸出の識別子
 * @returns 延長後の貸出
 * @throws {@link LendingError} 延長できない場合
 */
export async function extendLoan(id: string): Promise<Loan> {
  const { data, error } = await http.POST('/loans/{id}/extension', { params: { path: { id } } })
  return data ?? fail(error)
}

/**
 * 備品を返す。
 *
 * @param id - 返却する貸出の識別子
 * @returns 返却後の貸出
 * @throws {@link LendingError} すでに返却済みの場合
 */
export async function returnLoan(id: string): Promise<Loan> {
  const { data, error } = await http.POST('/loans/{id}/return', { params: { path: { id } } })
  return data ?? fail(error)
}

function fail(problem?: { detail?: string | null } | undefined): never {
  throw new LendingError(problem?.detail ?? '通信に失敗しました。時間をおいて試してください。')
}

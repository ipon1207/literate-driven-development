import type { components } from '../api/schema.gen.ts'

type LoanResponse = components['schemas']['LoanResponse']
type EquipmentResponse = components['schemas']['EquipmentResponse']

/**
 * サーバーから受け取る貸出1件。
 *
 * C# の `LoanResponse` から生成した型に名前を付けたもの。
 * 各項目の説明も C# のコメントがそのまま届く。
 *
 * 型エイリアスではなく interface にしているのは、関数の戻り値が
 * リファレンスで `Loan` と表示され、ここへたどれるようにするため。
 *
 * @category 型
 */
export interface Loan extends LoanResponse {}

/**
 * 貸出の状態。
 *
 * @useDeclaredType
 * @category 型
 */
export type LoanStatus = components['schemas']['LoanStatus']

/**
 * サーバーから受け取る備品1点。
 *
 * @category 型
 */
export interface Equipment extends EquipmentResponse {}

import { type FormEvent, useCallback, useEffect, useState } from 'react'
import {
  borrowEquipment,
  extendLoan,
  listEquipment,
  listLoans,
  registerEquipment,
  returnLoan,
} from '../api/client.ts'
import type { Equipment, Loan } from '../lending/index.ts'
import { LoanCard } from './LoanCard.tsx'

/** 端末の今日の日付を `YYYY-MM-DD` で返す。sv-SE はこの形式で日付を書く地域設定。 */
const localToday = () => new Date().toLocaleDateString('sv-SE')

/** 備品の登録、貸出、貸出の一覧を1つにまとめた画面。 */
export function App() {
  const [equipment, setEquipment] = useState<Equipment[]>([])
  const [loans, setLoans] = useState<Loan[]>([])
  const [error, setError] = useState<string>()

  /** 操作の後は必ず一覧を取り直す。並び順と状態の判定をサーバーに任せるため。 */
  const run = useCallback(async (action?: () => Promise<unknown>) => {
    try {
      await action?.()
      const [nextEquipment, nextLoans] = await Promise.all([listEquipment(), listLoans()])
      setEquipment(nextEquipment)
      setLoans(nextLoans)
      setError(undefined)
      return true
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : String(cause))
      return false
    }
  }, [])

  useEffect(() => void run(), [run])

  async function submit(
    event: FormEvent<HTMLFormElement>,
    send: (field: (name: string) => string) => Promise<unknown>,
  ) {
    event.preventDefault()
    const form = event.currentTarget
    const values = new FormData(form)
    if (await run(() => send((name) => String(values.get(name))))) form.reset()
  }

  const available = equipment.filter((item) => item.isAvailable)

  return (
    <main>
      <h1>備品貸出</h1>
      <form onSubmit={(event) => submit(event, (field) => registerEquipment(field('name')))}>
        <label>
          新しい備品 <input name="name" required />
        </label>
        <button>登録する</button>
      </form>
      <form
        onSubmit={(event) =>
          submit(event, (field) => borrowEquipment(field('equipment'), field('borrower')))
        }
      >
        <label>
          備品{' '}
          <select name="equipment" required>
            {available.map((item) => (
              <option key={item.id} value={item.id}>
                {item.name}
              </option>
            ))}
          </select>
        </label>
        <label>
          借りる人 <input name="borrower" required />
        </label>
        <button className="primary" disabled={available.length === 0}>
          借りる
        </button>
      </form>
      {error && <p role="alert">{error}</p>}
      {loans.map((loan) => (
        <LoanCard
          key={loan.id}
          loan={loan}
          today={localToday()}
          onExtend={(id) => run(() => extendLoan(id))}
          onReturn={(id) => run(() => returnLoan(id))}
        />
      ))}
    </main>
  )
}

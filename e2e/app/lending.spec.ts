import { AxeBuilder } from '@axe-core/playwright'
import { expect, test } from './lending.ts'

test('借りて、延長して、返す', async ({ lending }) => {
  await lending.register(['佐藤'], ['カメラ'])
  await lending.act('カメラ', '佐藤', '借りる')
  await expect(lending.card('カメラ')).toContainText('貸出中')

  await lending.move('貸出')
  const loan = lending.card('カメラ')
  await expect(loan).toContainText('あと14日')
  await loan.getByRole('button', { name: '延長する' }).click()
  await expect(loan).toContainText('あと21日')
  await expect(loan.getByRole('button', { name: '延長する' })).toBeDisabled()

  await loan.getByRole('button', { name: '返却する' }).click()
  await expect(loan).toContainText('返却済み')
  await lending.move('備品')
  await expect(lending.card('カメラ')).toContainText('借りられます')
})

test('予約した人に順番が回る', async ({ lending }) => {
  await lending.register(['佐藤', '鈴木', '田中'], ['カメラ'])
  await lending.act('カメラ', '佐藤', '借りる')
  await lending.act('カメラ', '鈴木', '予約する')
  await expect(lending.card('カメラ')).toContainText('1人が待っています')

  await lending.move('貸出')
  await expect(lending.card('カメラ').getByRole('button', { name: '延長する' })).toBeDisabled()
  await lending.card('カメラ').getByRole('button', { name: '返却する' }).click()
  await expect(lending.card('カメラ')).toContainText('返却済み')

  await lending.move('備品')
  await lending.act('カメラ', '田中', '借りる')
  await expect(lending.card('カメラ').getByRole('alert')).toHaveText('この備品は、先に予約した人がいます。')
  await lending.act('カメラ', '鈴木', '借りる')
  await expect(lending.card('カメラ')).toContainText('貸出中')
  await lending.move('概要')
  await expect(lending.page.getByRole('heading', { name: '順番待ち' })).toBeVisible()
  await expect(lending.row('カメラ')).toHaveCount(0)
})

test('修理に出して、戻す', async ({ lending }) => {
  await lending.register([], ['マイク'])
  await lending.card('マイク').getByLabel('症状').fill('音が出ない')
  await lending.card('マイク').getByRole('button', { name: '修理に出す' }).click()
  await expect(lending.card('マイク')).toContainText('修理中')

  await lending.move('概要')
  await lending.row('マイク').getByRole('button', { name: '修理を終える' }).click()
  await expect(lending.row('マイク')).toHaveCount(0)
  await lending.move('備品')
  await expect(lending.card('マイク')).toContainText('借りられます')
})

test('古い画面から借りようとすると、理由が分かる', async ({ lending, context }) => {
  await lending.register(['佐藤', '鈴木'], ['カメラ'])
  const other = await context.newPage()
  await other.goto('/app/equipment')
  const card = other.getByRole('article').filter({ hasText: lending.name('カメラ') })
  await card.getByLabel('利用者').first().selectOption({ label: lending.name('鈴木') })

  await lending.act('カメラ', '佐藤', '借りる')
  await expect(lending.card('カメラ')).toContainText('貸出中')
  await card.getByRole('button', { name: '借りる' }).click()
  await expect(card.getByRole('alert')).toHaveText('この備品は貸出中です。')
})

for (const [title, path] of Object.entries({
  概要: '/',
  備品: '/app/equipment',
  貸出: '/app/loans',
  利用者: '/app/members',
})) {
  test(`${title}のページを直接開け、読み上げや配色に問題がない`, async ({ lending, page }) => {
    await lending.register(['佐藤'], ['カメラ'])
    await lending.act('カメラ', '佐藤', '借りる')
    await expect(lending.card('カメラ')).toContainText('貸出中')

    await page.goto(path)
    await expect(page.getByRole('heading', { level: 1, name: title })).toBeVisible()
    await expect(page.getByText('読み込み中')).toHaveCount(0)
    const { violations } = await new AxeBuilder({ page }).analyze()
    expect(violations.map(({ id, nodes }) => `${id}: ${nodes[0]?.html}`)).toEqual([])
  })
}

import { test as base, expect, type Page } from '@playwright/test'

/** 画面の操作を、利用者の言葉で書くための道具。 */
export class Lending {
  private readonly suffix = crypto.randomUUID().slice(0, 8)

  constructor(readonly page: Page) {}

  /** ほかのテストと重ならない名前。 */
  name = (text: string) => `${text}-${this.suffix}`

  open = (path: string) => this.page.goto(path)

  move = (page: string) => this.page.getByRole('navigation').getByRole('link', { name: page, exact: true }).click()

  card = (equipment: string) => this.page.getByRole('article').filter({ hasText: this.name(equipment) })

  row = (text: string) => this.page.getByRole('listitem').filter({ hasText: this.name(text) })

  async register(members: string[], equipment: string[]) {
    await this.open('/app/members')
    for (const member of members) {
      await this.page.getByLabel('利用者名').fill(this.name(member))
      await this.page.getByRole('button', { name: '利用者を登録する' }).click()
      await expect(this.row(member)).toBeVisible()
    }
    await this.move('備品')
    await this.page.getByLabel('分類名').fill(this.name('分類'))
    await this.page.getByRole('button', { name: '分類を登録する' }).click()
    for (const item of equipment) {
      await this.page.getByLabel('分類', { exact: true }).selectOption({ label: this.name('分類') })
      await this.page.getByLabel('備品名').fill(this.name(item))
      await this.page.getByRole('button', { name: '備品を登録する' }).click()
      await expect(this.card(item)).toBeVisible()
    }
  }

  async act(equipment: string, member: string, action: '借りる' | '予約する') {
    const form = this.card(equipment).locator('form').filter({ has: this.page.getByRole('button', { name: action }) })
    await form.getByLabel('利用者').selectOption({ label: this.name(member) })
    await form.getByRole('button').click()
  }
}

export const test = base.extend<{ lending: Lending }>({
  lending: async ({ page }, use) => use(new Lending(page)),
})

export { expect }

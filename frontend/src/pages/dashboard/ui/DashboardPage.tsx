import { OverviewPanel } from '@/widgets/overview-panel'
import { RepairList } from '@/widgets/repair-list'
import { WaitingList } from '@/widgets/waiting-list'

/** 全体の様子と、対応を待っている物を見るページ。 */
export function DashboardPage() {
  return (
    <>
      <h1>概要</h1>
      <OverviewPanel />
      <h2>順番待ち</h2>
      <WaitingList />
      <h2>修理中</h2>
      <RepairList />
    </>
  )
}

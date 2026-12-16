import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { BrowserRouter, NavLink, Route, Routes } from 'react-router'
import { DashboardPage } from '@/pages/dashboard'
import { EquipmentPage } from '@/pages/equipment'
import { LoansPage } from '@/pages/loans'
import { MembersPage } from '@/pages/members'

const PAGES = [
  { path: '/', label: '概要', page: <DashboardPage /> },
  { path: '/app/equipment', label: '備品', page: <EquipmentPage /> },
  { path: '/app/loans', label: '貸出', page: <LoansPage /> },
  { path: '/app/members', label: '利用者', page: <MembersPage /> },
]

const queries = new QueryClient()

/** ページの切り替えと、全ページで共有する仕組みの組み立て。 */
export function App() {
  return (
    <QueryClientProvider client={queries}>
      <BrowserRouter>
        <nav>
          {PAGES.map(({ path, label }) => (
            <NavLink key={path} to={path} end>
              {label}
            </NavLink>
          ))}
        </nav>
        <main>
          <Routes>
            {PAGES.map(({ path, page }) => (
              <Route key={path} path={path} element={page} />
            ))}
          </Routes>
        </main>
      </BrowserRouter>
    </QueryClientProvider>
  )
}

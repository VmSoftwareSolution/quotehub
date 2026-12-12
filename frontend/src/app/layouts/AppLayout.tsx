import { useAuth } from 'react-oidc-context'
import { Link, NavLink, Outlet } from 'react-router'
import { hasRole, roleLabels, useSession } from '@/entities/session'
import { cn } from '@/shared/lib/cn'
import { Badge } from '@/shared/ui/Badge'
import { Button } from '@/shared/ui/Button'

const navLinkClassName = ({ isActive }: { isActive: boolean }) =>
  cn(
    'rounded-lg px-3 py-2 text-sm font-medium transition-colors',
    isActive ? 'bg-slate-100 text-slate-900' : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900',
  )

export function AppLayout() {
  const auth = useAuth()
  const session = useSession()
  const isSuperAdmin = hasRole(session, 'super_admin')

  return (
    <div className="min-h-dvh bg-slate-50 text-slate-900">
      <header className="sticky top-0 z-10 border-b border-slate-200 bg-white/90 backdrop-blur">
        <div className="mx-auto flex h-16 max-w-6xl items-center gap-6 px-4 sm:px-6">
          <Link to="/" className="flex items-center gap-2 font-semibold tracking-tight">
            <span className="grid size-8 place-items-center rounded-lg bg-indigo-600 text-sm text-white" aria-hidden="true">
              Q
            </span>
            QuoteHub
          </Link>

          <nav aria-label="Principal" className="hidden items-center gap-1 sm:flex">
            <NavLink to="/" end className={navLinkClassName}>
              Inicio
            </NavLink>
            {isSuperAdmin ? (
              <NavLink to="/admin/tenants" className={navLinkClassName}>
                Espacios de trabajo
              </NavLink>
            ) : (
              <NavLink to="/workspaces" className={navLinkClassName}>
                Mis espacios de trabajo
              </NavLink>
            )}
          </nav>

          <div className="ml-auto flex items-center gap-3">
            <div className="hidden text-right sm:block">
              <p className="text-sm font-medium leading-tight">{session?.name}</p>
              {session?.email && <p className="text-xs text-slate-500">{session.email}</p>}
            </div>
            {isSuperAdmin && <Badge>{roleLabels.super_admin}</Badge>}
            <Button variant="secondary" size="sm" onClick={() => void auth.signoutRedirect()}>
              Cerrar sesión
            </Button>
          </div>
        </div>
      </header>

      <main className="px-4 py-8 sm:px-6 sm:py-10">
        <Outlet />
      </main>
    </div>
  )
}

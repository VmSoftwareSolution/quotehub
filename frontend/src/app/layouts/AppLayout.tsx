import { useState } from 'react'
import { useAuth } from 'react-oidc-context'
import { Link, NavLink, Outlet, ScrollRestoration } from 'react-router'
import { hasRole, roleLabels, useSession } from '@/entities/session'
import { useMyWorkspaces } from '@/entities/workspace'
import { cn } from '@/shared/lib/cn'
import { Avatar } from '@/shared/ui/Avatar'
import { Badge } from '@/shared/ui/Badge'
import { DropdownMenu, menuItemClassName } from '@/shared/ui/DropdownMenu'
import { Toaster } from '@/shared/ui/Toaster'

interface NavItem {
  to: string
  label: string
  end?: boolean
}

const desktopLinkClassName = ({ isActive }: { isActive: boolean }) =>
  cn(
    'rounded-lg px-3 py-2 text-sm font-medium transition-colors focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600',
    isActive ? 'bg-indigo-50 text-indigo-700' : 'text-slate-600 hover:bg-slate-50 hover:text-slate-900',
  )

const mobileLinkClassName = ({ isActive }: { isActive: boolean }) =>
  cn(
    'block rounded-lg px-3 py-2.5 text-base font-medium transition-colors',
    isActive ? 'bg-indigo-50 text-indigo-700' : 'text-slate-700 hover:bg-slate-50',
  )

export function AppLayout() {
  const auth = useAuth()
  const session = useSession()
  const workspaces = useMyWorkspaces()
  const [isMobileMenuOpen, setIsMobileMenuOpen] = useState(false)
  const isSuperAdmin = hasRole(session, 'super_admin')
  const hasWorkspaces = (workspaces.data?.length ?? 0) > 0
  const userName = session?.name ?? 'Usuario'

  const navItems: NavItem[] = [
    ...(isSuperAdmin
      ? [
          { to: '/', label: 'Inicio', end: true },
          { to: '/admin/tenants', label: 'Espacios de trabajo' },
        ]
      : []),
    ...(!isSuperAdmin || hasWorkspaces ? [{ to: '/workspaces', label: 'Mis espacios de trabajo' }] : []),
  ]

  const signOut = () => void auth.signoutRedirect()
  const closeMobileMenu = () => setIsMobileMenuOpen(false)

  return (
    <div className="min-h-dvh bg-slate-50 text-slate-900">
      <a
        href="#main-content"
        className="sr-only z-50 rounded-lg bg-white px-4 py-2 text-sm font-medium text-indigo-700 shadow focus:not-sr-only focus:fixed focus:top-3 focus:left-3"
      >
        Saltar al contenido
      </a>

      <header className="sticky top-0 z-20 border-b border-slate-200 bg-white/90 backdrop-blur">
        <div className="mx-auto flex h-16 max-w-6xl items-center gap-4 px-4 sm:gap-6 sm:px-6">
          <Link to="/" className="flex items-center gap-2 font-semibold tracking-tight" onClick={closeMobileMenu}>
            <span className="grid size-8 place-items-center rounded-lg bg-indigo-600 text-sm text-white" aria-hidden="true">
              Q
            </span>
            QuoteHub
          </Link>

          <nav aria-label="Principal" className="hidden items-center gap-1 md:flex">
            {navItems.map((item) => (
              <NavLink key={item.to} to={item.to} end={item.end} className={desktopLinkClassName}>
                {item.label}
              </NavLink>
            ))}
          </nav>

          <div className="ml-auto flex items-center gap-2">
            <div className="hidden md:block">
              <DropdownMenu
                label="Menú de la cuenta"
                triggerClassName="flex items-center gap-2 rounded-full p-0.5 pr-2 transition-colors hover:bg-slate-100 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600"
                trigger={
                  <>
                    <Avatar name={userName} seed={session?.email ?? userName} className="size-8 rounded-full" />
                    <span className="max-w-40 truncate text-sm font-medium text-slate-700">{userName}</span>
                    {chevronDownIcon}
                  </>
                }
              >
                {(close) => (
                  <>
                    <div className="border-b border-slate-100 px-4 py-3">
                      <p className="truncate text-sm font-medium text-slate-900">{userName}</p>
                      {session?.email && <p className="truncate text-xs text-slate-500">{session.email}</p>}
                      {isSuperAdmin && (
                        <div className="mt-2">
                          <Badge>{roleLabels.super_admin}</Badge>
                        </div>
                      )}
                    </div>
                    {hasWorkspaces && (
                      <Link role="menuitem" to="/workspaces" className={menuItemClassName} onClick={close}>
                        {switchIcon}
                        Cambiar de espacio de trabajo
                      </Link>
                    )}
                    <button type="button" role="menuitem" className={menuItemClassName} onClick={signOut}>
                      {signOutIcon}
                      Cerrar sesión
                    </button>
                  </>
                )}
              </DropdownMenu>
            </div>

            <button
              type="button"
              className="inline-flex size-10 items-center justify-center rounded-lg text-slate-600 transition-colors hover:bg-slate-100 focus-visible:outline-2 focus-visible:outline-indigo-600 md:hidden"
              aria-label={isMobileMenuOpen ? 'Cerrar menú' : 'Abrir menú'}
              aria-expanded={isMobileMenuOpen}
              aria-controls="mobile-menu"
              onClick={() => setIsMobileMenuOpen((open) => !open)}
            >
              {isMobileMenuOpen ? closeIcon : menuIcon}
            </button>
          </div>
        </div>

        {isMobileMenuOpen && (
          <div id="mobile-menu" className="border-t border-slate-200 bg-white px-4 pt-3 pb-4 md:hidden">
            <nav aria-label="Principal" className="space-y-1">
              {navItems.map((item) => (
                <NavLink key={item.to} to={item.to} end={item.end} className={mobileLinkClassName} onClick={closeMobileMenu}>
                  {item.label}
                </NavLink>
              ))}
            </nav>
            <div className="mt-3 flex items-center gap-3 border-t border-slate-100 pt-3">
              <Avatar name={userName} seed={session?.email ?? userName} className="size-10 rounded-full" />
              <div className="min-w-0 flex-1">
                <p className="truncate text-sm font-medium text-slate-900">{userName}</p>
                {session?.email && <p className="truncate text-xs text-slate-500">{session.email}</p>}
              </div>
              {isSuperAdmin && <Badge>{roleLabels.super_admin}</Badge>}
            </div>
            <button
              type="button"
              onClick={signOut}
              className="mt-3 flex w-full items-center gap-3 rounded-lg px-3 py-2.5 text-base font-medium text-slate-700 hover:bg-slate-50"
            >
              {signOutIcon}
              Cerrar sesión
            </button>
          </div>
        )}
      </header>

      <main id="main-content" tabIndex={-1} className="px-4 py-8 focus:outline-none sm:px-6 sm:py-10">
        <Outlet />
      </main>

      <Toaster />
      <ScrollRestoration />
    </div>
  )
}

const chevronDownIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-4 text-slate-400">
    <path fillRule="evenodd" d="M5.22 8.22a.75.75 0 0 1 1.06 0L10 11.94l3.72-3.72a.75.75 0 1 1 1.06 1.06l-4.25 4.25a.75.75 0 0 1-1.06 0L5.22 9.28a.75.75 0 0 1 0-1.06Z" clipRule="evenodd" />
  </svg>
)

const switchIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-5 text-slate-400">
    <path fillRule="evenodd" d="M13.2 2.24a.75.75 0 0 0 .04 1.06l2.1 1.95H6.75a.75.75 0 0 0 0 1.5h8.59l-2.1 1.95a.75.75 0 1 0 1.02 1.1l3.5-3.25a.75.75 0 0 0 0-1.1l-3.5-3.25a.75.75 0 0 0-1.06.04Zm-6.4 8a.75.75 0 0 0-1.06-.04l-3.5 3.25a.75.75 0 0 0 0 1.1l3.5 3.25a.75.75 0 1 0 1.02-1.1l-2.1-1.95h8.59a.75.75 0 0 0 0-1.5H4.66l2.1-1.95a.75.75 0 0 0 .04-1.06Z" clipRule="evenodd" />
  </svg>
)

const signOutIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-5 text-slate-400">
    <path fillRule="evenodd" d="M3 4.25A2.25 2.25 0 0 1 5.25 2h5.5A2.25 2.25 0 0 1 13 4.25v2a.75.75 0 0 1-1.5 0v-2a.75.75 0 0 0-.75-.75h-5.5a.75.75 0 0 0-.75.75v11.5c0 .414.336.75.75.75h5.5a.75.75 0 0 0 .75-.75v-2a.75.75 0 0 1 1.5 0v2A2.25 2.25 0 0 1 10.75 18h-5.5A2.25 2.25 0 0 1 3 15.75V4.25Z" clipRule="evenodd" />
    <path fillRule="evenodd" d="M19 10a.75.75 0 0 0-.75-.75H8.704l1.048-.943a.75.75 0 1 0-1.004-1.114l-2.5 2.25a.75.75 0 0 0 0 1.114l2.5 2.25a.75.75 0 1 0 1.004-1.114l-1.048-.943h9.546A.75.75 0 0 0 19 10Z" clipRule="evenodd" />
  </svg>
)

const menuIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-6">
    <path fillRule="evenodd" d="M2 4.75A.75.75 0 0 1 2.75 4h14.5a.75.75 0 0 1 0 1.5H2.75A.75.75 0 0 1 2 4.75ZM2 10a.75.75 0 0 1 .75-.75h14.5a.75.75 0 0 1 0 1.5H2.75A.75.75 0 0 1 2 10Zm0 5.25a.75.75 0 0 1 .75-.75h14.5a.75.75 0 0 1 0 1.5H2.75a.75.75 0 0 1-.75-.75Z" clipRule="evenodd" />
  </svg>
)

const closeIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-6">
    <path d="M6.28 5.22a.75.75 0 0 0-1.06 1.06L8.94 10l-3.72 3.72a.75.75 0 1 0 1.06 1.06L10 11.06l3.72 3.72a.75.75 0 1 0 1.06-1.06L11.06 10l3.72-3.72a.75.75 0 0 0-1.06-1.06L10 8.94 6.28 5.22Z" />
  </svg>
)

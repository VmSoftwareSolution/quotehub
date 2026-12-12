import { Link, NavLink, Outlet, useParams } from 'react-router'
import { memberRoleLabels, useMyWorkspaces } from '@/entities/workspace'
import { describeApiError } from '@/shared/api'
import { cn } from '@/shared/lib/cn'
import { Alert } from '@/shared/ui/Alert'
import { Avatar } from '@/shared/ui/Avatar'
import { Badge } from '@/shared/ui/Badge'
import { Button } from '@/shared/ui/Button'
import { DropdownMenu, menuItemClassName } from '@/shared/ui/DropdownMenu'
import { EmptyState } from '@/shared/ui/EmptyState'
import { Skeleton } from '@/shared/ui/Skeleton'

const tabClassName = ({ isActive }: { isActive: boolean }) =>
  cn(
    'inline-flex items-center gap-2 border-b-2 px-1 pb-3 text-sm font-medium whitespace-nowrap transition-colors focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600',
    isActive ? 'border-indigo-600 text-indigo-700' : 'border-transparent text-slate-500 hover:border-slate-300 hover:text-slate-700',
  )

export function WorkspaceLayout() {
  const { tenantId = '' } = useParams()
  const workspaces = useMyWorkspaces()
  const workspace = workspaces.data?.find((candidate) => candidate.tenant_id === tenantId)
  const otherWorkspaces = workspaces.data?.filter((candidate) => candidate.tenant_id !== tenantId) ?? []

  if (workspaces.isPending) {
    return (
      <div className="mx-auto max-w-6xl" aria-busy="true" aria-label="Cargando espacio de trabajo">
        <div className="flex items-center gap-4">
          <Skeleton className="size-14 rounded-2xl" />
          <div className="space-y-2">
            <Skeleton className="h-4 w-32" />
            <Skeleton className="h-7 w-64" />
          </div>
        </div>
        <Skeleton className="mt-8 h-64 rounded-2xl" />
      </div>
    )
  }

  if (workspaces.isError) {
    return (
      <div className="mx-auto max-w-3xl">
        <Alert tone="error" title="No pudimos cargar el espacio de trabajo">
          <p>{describeApiError(workspaces.error)}</p>
          <Button variant="secondary" size="sm" className="mt-3" onClick={() => void workspaces.refetch()}>
            Reintentar
          </Button>
        </Alert>
      </div>
    )
  }

  if (!workspace) {
    return (
      <div className="mx-auto max-w-3xl rounded-2xl border border-slate-200 bg-white shadow-sm">
        <EmptyState
          icon={lockIcon}
          title="Este espacio de trabajo no está disponible"
          description="No perteneces a este espacio de trabajo o fue desactivado. Si crees que es un error, comunícate con su administrador."
          action={
            <Link to="/workspaces" className="text-sm font-medium text-indigo-600 hover:text-indigo-500">
              Ver mis espacios de trabajo
            </Link>
          }
        />
      </div>
    )
  }

  const basePath = `/workspaces/${workspace.tenant_id}`

  return (
    <div className="mx-auto max-w-6xl">
      <div className="mb-8 border-b border-slate-200">
        <div className="flex flex-wrap items-center gap-4 pb-5">
          <Avatar name={workspace.display_name} seed={workspace.tenant_id} className="size-12 rounded-xl text-sm sm:size-14 sm:rounded-2xl sm:text-base" />
          <div className="min-w-0 flex-1">
            <p className="text-sm font-medium text-indigo-600">Espacio de trabajo</p>
            <div className="flex flex-wrap items-center gap-x-3 gap-y-1">
              <h1 className="truncate text-xl font-semibold tracking-tight text-slate-900 sm:text-2xl">{workspace.display_name}</h1>
              <Badge tone={workspace.role === 'admin' ? 'indigo' : 'slate'}>{memberRoleLabels[workspace.role]}</Badge>
            </div>
            {workspace.legal_name && <p className="truncate text-sm text-slate-500">{workspace.legal_name}</p>}
          </div>
          {otherWorkspaces.length > 0 && (
            <DropdownMenu
              label="Cambiar de espacio de trabajo"
              triggerClassName="inline-flex h-10 items-center gap-2 rounded-lg bg-white px-3 text-sm font-medium text-slate-700 shadow-sm ring-1 ring-inset ring-slate-300 transition-colors hover:bg-slate-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600"
              trigger={
                <>
                  {switchIcon}
                  <span>Cambiar de espacio</span>
                </>
              }
            >
              {(close) => (
                <>
                  <p className="px-4 pt-2 pb-1 text-xs font-medium uppercase tracking-wide text-slate-400">Tus espacios de trabajo</p>
                  {otherWorkspaces.map((candidate) => (
                    <Link
                      key={candidate.tenant_id}
                      role="menuitem"
                      to={`/workspaces/${candidate.tenant_id}`}
                      className={menuItemClassName}
                      onClick={close}
                    >
                      <Avatar name={candidate.display_name} seed={candidate.tenant_id} className="size-8 rounded-lg" />
                      <span className="min-w-0 flex-1">
                        <span className="block truncate font-medium text-slate-900">{candidate.display_name}</span>
                        <span className="block text-xs text-slate-500">{memberRoleLabels[candidate.role]}</span>
                      </span>
                    </Link>
                  ))}
                  <div className="mt-1 border-t border-slate-100 pt-1">
                    <Link role="menuitem" to="/workspaces" className={menuItemClassName} onClick={close}>
                      Ver todos los espacios
                    </Link>
                  </div>
                </>
              )}
            </DropdownMenu>
          )}
        </div>

        <nav aria-label="Secciones del espacio de trabajo" className="-mb-px flex gap-6 overflow-x-auto">
          <NavLink to={basePath} end className={tabClassName}>
            Inicio
          </NavLink>
          <NavLink to={`${basePath}/quote-reasons`} className={tabClassName}>
            Motivos de cotización
          </NavLink>
          {workspace.role === 'admin' && (
            <NavLink to={`${basePath}/users`} className={tabClassName}>
              Usuarios
            </NavLink>
          )}
        </nav>
      </div>

      <Outlet />
    </div>
  )
}

const switchIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-4 text-slate-400">
    <path fillRule="evenodd" d="M13.2 2.24a.75.75 0 0 0 .04 1.06l2.1 1.95H6.75a.75.75 0 0 0 0 1.5h8.59l-2.1 1.95a.75.75 0 1 0 1.02 1.1l3.5-3.25a.75.75 0 0 0 0-1.1l-3.5-3.25a.75.75 0 0 0-1.06.04Zm-6.4 8a.75.75 0 0 0-1.06-.04l-3.5 3.25a.75.75 0 0 0 0 1.1l3.5 3.25a.75.75 0 1 0 1.02-1.1l-2.1-1.95h8.59a.75.75 0 0 0 0-1.5H4.66l2.1-1.95a.75.75 0 0 0 .04-1.06Z" clipRule="evenodd" />
  </svg>
)

const lockIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6">
    <path fillRule="evenodd" d="M10 1a4.5 4.5 0 0 0-4.5 4.5V9H5a2 2 0 0 0-2 2v6a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2v-6a2 2 0 0 0-2-2h-.5V5.5A4.5 4.5 0 0 0 10 1Zm3 8V5.5a3 3 0 1 0-6 0V9h6Z" clipRule="evenodd" />
  </svg>
)

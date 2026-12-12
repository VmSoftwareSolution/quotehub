import { Link, Outlet, useParams } from 'react-router'
import { useMyWorkspaces } from '@/entities/workspace'
import { describeApiError } from '@/shared/api'
import { Alert } from '@/shared/ui/Alert'
import { Button } from '@/shared/ui/Button'
import { EmptyState } from '@/shared/ui/EmptyState'
import { Skeleton } from '@/shared/ui/Skeleton'
import { WorkspacePillNav, WorkspaceSidebarNav } from './WorkspaceNav'
import { WorkspaceSwitcher } from './WorkspaceSwitcher'

export function WorkspaceLayout() {
  const { tenantId = '' } = useParams()
  const workspaces = useMyWorkspaces()
  const workspace = workspaces.data?.find((candidate) => candidate.tenant_id === tenantId)
  const otherWorkspaces = workspaces.data?.filter((candidate) => candidate.tenant_id !== tenantId) ?? []

  if (workspaces.isPending) {
    return (
      <div className="mx-auto max-w-7xl" aria-busy="true" aria-label="Cargando espacio de trabajo">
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
    <div className="-mx-4 -mt-8 sm:-mx-6 sm:-mt-10 lg:mx-0 lg:mt-0">
      <div className="sticky top-16 z-10 border-b border-slate-200 bg-slate-50/95 backdrop-blur lg:hidden">
        <div className="flex items-center gap-2 px-4 pt-2 sm:px-6">
          <WorkspaceSwitcher workspace={workspace} otherWorkspaces={otherWorkspaces} className="flex-1" />
          <Link
            to={`${basePath}/quotes/new`}
            aria-label="Nueva cuenta de cobro"
            className="inline-flex size-10 shrink-0 items-center justify-center rounded-lg bg-indigo-600 text-white shadow-sm hover:bg-indigo-500"
          >
            <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-5">
              <path d="M10.75 4.75a.75.75 0 0 0-1.5 0v4.5h-4.5a.75.75 0 0 0 0 1.5h4.5v4.5a.75.75 0 0 0 1.5 0v-4.5h4.5a.75.75 0 0 0 0-1.5h-4.5v-4.5Z" />
            </svg>
          </Link>
        </div>
        <WorkspacePillNav basePath={basePath} role={workspace.role} />
      </div>

      <div className="mx-auto max-w-7xl lg:grid lg:grid-cols-[14rem_minmax(0,1fr)] lg:gap-8">
        <aside className="hidden lg:block">
          <div className="sticky top-24 space-y-5">
            <WorkspaceSwitcher workspace={workspace} otherWorkspaces={otherWorkspaces} className="-mx-2" />
            <WorkspaceSidebarNav basePath={basePath} role={workspace.role} />
          </div>
        </aside>
        <div className="min-w-0 px-4 pt-6 sm:px-6 lg:px-0 lg:pt-0">
          <Outlet />
        </div>
      </div>
    </div>
  )
}

const lockIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6">
    <path fillRule="evenodd" d="M10 1a4.5 4.5 0 0 0-4.5 4.5V9H5a2 2 0 0 0-2 2v6a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2v-6a2 2 0 0 0-2-2h-.5V5.5A4.5 4.5 0 0 0 10 1Zm3 8V5.5a3 3 0 1 0-6 0V9h6Z" clipRule="evenodd" />
  </svg>
)

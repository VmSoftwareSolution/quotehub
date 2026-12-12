import { Link, useParams } from 'react-router'
import { memberRoleLabels, useMyWorkspaces } from '@/entities/workspace'
import { describeApiError } from '@/shared/api'
import { Alert } from '@/shared/ui/Alert'
import { Avatar } from '@/shared/ui/Avatar'
import { Badge } from '@/shared/ui/Badge'
import { EmptyState } from '@/shared/ui/EmptyState'
import { Skeleton } from '@/shared/ui/Skeleton'

const lockIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6">
    <path
      fillRule="evenodd"
      d="M10 1a4.5 4.5 0 0 0-4.5 4.5V9H5a2 2 0 0 0-2 2v6a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2v-6a2 2 0 0 0-2-2h-.5V5.5A4.5 4.5 0 0 0 10 1Zm3 8V5.5a3 3 0 1 0-6 0V9h6Z"
      clipRule="evenodd"
    />
  </svg>
)

const backLinkClassName = 'text-sm font-medium text-indigo-600 hover:text-indigo-500'

export function WorkspacePage() {
  const { tenantId } = useParams()
  const workspaces = useMyWorkspaces()
  const workspace = workspaces.data?.find((candidate) => candidate.tenant_id === tenantId)
  const hasOtherWorkspaces = (workspaces.data?.length ?? 0) > 1

  if (workspaces.isPending) {
    return (
      <div className="mx-auto max-w-5xl" aria-busy="true" aria-label="Cargando espacio de trabajo">
        <Skeleton className="h-16 w-80 rounded-xl" />
        <Skeleton className="mt-8 h-40 rounded-2xl" />
      </div>
    )
  }

  if (workspaces.isError) {
    return (
      <div className="mx-auto max-w-3xl">
        <Alert tone="error" title="No pudimos cargar el espacio de trabajo">
          {describeApiError(workspaces.error)}
        </Alert>
      </div>
    )
  }

  if (!workspace) {
    return (
      <div className="mx-auto max-w-3xl rounded-2xl border border-slate-200 bg-white">
        <EmptyState
          icon={lockIcon}
          title="Este espacio de trabajo no está disponible"
          description="No perteneces a este espacio de trabajo o fue desactivado."
          action={
            <Link to="/workspaces" className={backLinkClassName}>
              Ver mis espacios de trabajo
            </Link>
          }
        />
      </div>
    )
  }

  return (
    <div className="mx-auto max-w-5xl">
      <header className="mb-8 flex flex-wrap items-center gap-4">
        <Avatar name={workspace.display_name} seed={workspace.tenant_id} className="size-14 rounded-2xl text-base" />
        <div className="min-w-0 flex-1">
          <p className="text-sm font-medium text-indigo-600">Espacio de trabajo</p>
          <h1 className="truncate text-2xl font-semibold tracking-tight text-slate-900">{workspace.display_name}</h1>
          {workspace.legal_name && <p className="truncate text-sm text-slate-500">{workspace.legal_name}</p>}
        </div>
        <div className="flex items-center gap-3">
          <Badge>{memberRoleLabels[workspace.role]}</Badge>
          {hasOtherWorkspaces && (
            <Link to="/workspaces" className={backLinkClassName}>
              Cambiar de espacio de trabajo
            </Link>
          )}
        </div>
      </header>

      <div className="rounded-2xl border border-dashed border-slate-300 bg-white p-10 text-center">
        <h2 className="font-semibold text-slate-900">Pronto verás aquí tus cotizaciones</h2>
        <p className="mt-1 text-sm text-slate-500">Estamos habilitando los módulos de tu espacio de trabajo.</p>
      </div>
    </div>
  )
}

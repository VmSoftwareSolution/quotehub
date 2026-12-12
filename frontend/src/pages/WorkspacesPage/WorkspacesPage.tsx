import { Navigate } from 'react-router'
import { useSession } from '@/entities/session'
import { useMyWorkspaces, WorkspaceCard } from '@/entities/workspace'
import { describeApiError } from '@/shared/api'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Alert } from '@/shared/ui/Alert'
import { Button } from '@/shared/ui/Button'
import { EmptyState } from '@/shared/ui/EmptyState'
import { PageHeader } from '@/shared/ui/PageHeader'
import { Skeleton } from '@/shared/ui/Skeleton'

const buildingIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6">
    <path
      fillRule="evenodd"
      d="M4 3.5A1.5 1.5 0 0 1 5.5 2h6A1.5 1.5 0 0 1 13 3.5V7h1.5A1.5 1.5 0 0 1 16 8.5V16h.25a.75.75 0 0 1 0 1.5H3.75a.75.75 0 0 1 0-1.5H4V3.5Zm7.5 12.5V3.5h-6V16h1.75v-2.25a.75.75 0 0 1 .75-.75h1a.75.75 0 0 1 .75.75V16h1.75Zm1.5 0h1.5V8.5H13V16ZM7 5.75A.75.75 0 0 1 7.75 5h.5a.75.75 0 0 1 0 1.5h-.5A.75.75 0 0 1 7 5.75ZM7.75 8a.75.75 0 0 0 0 1.5h.5a.75.75 0 0 0 0-1.5h-.5ZM7 11.75a.75.75 0 0 1 .75-.75h.5a.75.75 0 0 1 0 1.5h-.5a.75.75 0 0 1-.75-.75Z"
      clipRule="evenodd"
    />
  </svg>
)

export function WorkspacesPage() {
  const session = useSession()
  const workspaces = useMyWorkspaces()
  const onlyWorkspace = workspaces.data?.length === 1 ? workspaces.data[0] : undefined
  useDocumentTitle('Mis espacios de trabajo')

  if (onlyWorkspace) {
    return <Navigate to={`/workspaces/${onlyWorkspace.tenant_id}`} replace />
  }

  return (
    <div className="mx-auto max-w-3xl">
      <PageHeader title={`Hola, ${session?.name ?? ''}`} description="Elige el espacio de trabajo al que quieres ingresar." />

      {workspaces.isPending && (
        <div className="grid gap-3" aria-busy="true" aria-label="Cargando espacios de trabajo">
          <Skeleton className="h-20 rounded-2xl" />
          <Skeleton className="h-20 rounded-2xl" />
        </div>
      )}

      {workspaces.isError && (
        <Alert tone="error" title="No pudimos cargar tus espacios de trabajo">
          <p>{describeApiError(workspaces.error)}</p>
          <Button variant="secondary" size="sm" className="mt-3" onClick={() => void workspaces.refetch()}>
            Reintentar
          </Button>
        </Alert>
      )}

      {workspaces.data?.length === 0 && (
        <div className="rounded-2xl border border-dashed border-slate-300 bg-white">
          <EmptyState
            icon={buildingIcon}
            title="No tienes espacios de trabajo habilitados"
            description="Tu usuario no pertenece a ningún espacio de trabajo activo. Comunícate con el administrador de tu empresa."
          />
        </div>
      )}

      {workspaces.data && workspaces.data.length > 1 && (
        <ul className="grid gap-3">
          {workspaces.data.map((workspace) => (
            <li key={workspace.tenant_id}>
              <WorkspaceCard workspace={workspace} to={`/workspaces/${workspace.tenant_id}`} />
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}

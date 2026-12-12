import type { ReactNode } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { ClientDocument, ClientStatusBadge, useClient } from '@/entities/client'
import { DeleteClientButton } from '@/features/delete-client'
import { ReactivateClientButton } from '@/features/reactivate-client'
import { UpdateClientForm } from '@/features/update-client'
import { ApiError, describeApiError } from '@/shared/api'
import { cn } from '@/shared/lib/cn'
import { leaveWithoutGuard } from '@/shared/lib/navigation-state'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Breadcrumbs } from '@/shared/ui/Breadcrumbs'
import { Button } from '@/shared/ui/Button'
import { EmptyState } from '@/shared/ui/EmptyState'
import { PageHeader } from '@/shared/ui/PageHeader'
import { Skeleton } from '@/shared/ui/Skeleton'

export function EditClientPage() {
  const { tenantId = '', clientId = '' } = useParams()
  const navigate = useNavigate()
  const client = useClient(tenantId, clientId)
  const clientsPath = `/workspaces/${tenantId}/clients`

  useDocumentTitle(client.data ? `Editar cliente ${client.data.name}` : 'Editar cliente')

  function goToList() {
    void navigate(clientsPath, { state: leaveWithoutGuard })
  }

  return (
    <div className="mx-auto max-w-5xl">
      <Breadcrumbs
        items={[{ label: 'Clientes', to: clientsPath }, { label: client.data?.name ?? 'Editar cliente' }]}
      />

      {client.isPending && <EditClientSkeleton />}

      {client.isError && (
        <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
          <EmptyState
            icon={warningIcon}
            title={isNotFound(client.error) ? 'El cliente no existe' : 'No se pudo cargar el cliente'}
            description={
              isNotFound(client.error)
                ? 'Puede que la dirección esté mal escrita. Búscalo de nuevo en el listado.'
                : describeApiError(client.error)
            }
            action={
              isNotFound(client.error) ? (
                <Link to={clientsPath} className="text-sm font-medium text-indigo-600 hover:text-indigo-500">
                  Ver clientes
                </Link>
              ) : (
                <Button variant="secondary" onClick={() => void client.refetch()} isLoading={client.isFetching}>
                  Reintentar
                </Button>
              )
            }
          />
        </div>
      )}

      {client.data && (
        <>
          <PageHeader
            title={client.data.name}
            badges={
              <>
                <ClientDocument client={client.data} />
                <ClientStatusBadge isActive={client.data.is_active} />
              </>
            }
            description="Edita la identificación, la ubicación y el contacto del cliente. Los cambios aplican a las nuevas cuentas de cobro."
          />

          <UpdateClientForm key={client.data.id} tenantId={tenantId} client={client.data} backTo={clientsPath} />

          {client.data.is_active ? (
            <StatusZone
              tone="danger"
              title="Eliminar cliente"
              description="Queda inactivo y no se podrá elegir en nuevas cuentas de cobro. La información se conserva y puedes reactivarlo después."
              action={
                <DeleteClientButton tenantId={tenantId} client={client.data} appearance="standalone" onDeleted={goToList} />
              }
            />
          ) : (
            <StatusZone
              tone="inactive"
              title="Cliente inactivo"
              description="No está disponible para nuevas cuentas de cobro. Al reactivarlo vuelve a aparecer en la lista de clientes."
              action={<ReactivateClientButton tenantId={tenantId} client={client.data} />}
            />
          )}
        </>
      )}
    </div>
  )
}

interface StatusZoneProps {
  tone: 'danger' | 'inactive'
  title: string
  description: string
  action: ReactNode
}

function StatusZone({ tone, title, description, action }: StatusZoneProps) {
  return (
    <section
      aria-labelledby="status-zone-title"
      className={cn(
        'mt-8 flex flex-col gap-4 rounded-2xl border bg-white p-6 shadow-sm sm:flex-row sm:items-center sm:justify-between sm:p-8',
        tone === 'danger' ? 'border-red-200' : 'border-slate-300',
      )}
    >
      <div>
        <h2 id="status-zone-title" className="text-base font-semibold text-slate-900">
          {title}
        </h2>
        <p className="mt-1 max-w-xl text-sm text-slate-500">{description}</p>
      </div>
      <div className="shrink-0">{action}</div>
    </section>
  )
}

function isNotFound(error: unknown): boolean {
  return error instanceof ApiError && error.status === 404
}

function EditClientSkeleton() {
  return (
    <div role="status" aria-label="Cargando cliente" className="space-y-6">
      <div className="space-y-2">
        <Skeleton className="h-4 w-28" />
        <Skeleton className="h-7 w-64" />
      </div>
      <div className="space-y-4 rounded-2xl border border-slate-200 bg-white p-8 shadow-sm">
        {Array.from({ length: 3 }, (_, index) => (
          <Skeleton key={index} className="h-10 w-full" />
        ))}
      </div>
    </div>
  )
}

const warningIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6 text-red-500">
    <path
      fillRule="evenodd"
      d="M8.49 2.87c.66-1.16 2.36-1.16 3.02 0l6.28 11.04c.66 1.16-.18 2.59-1.51 2.59H3.72c-1.33 0-2.17-1.43-1.51-2.59L8.49 2.87ZM10 6a.75.75 0 0 1 .75.75v3.5a.75.75 0 0 1-1.5 0v-3.5A.75.75 0 0 1 10 6Zm0 9a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z"
      clipRule="evenodd"
    />
  </svg>
)

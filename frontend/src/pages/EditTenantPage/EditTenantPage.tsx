import type { ReactNode } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { TenantStatusBadge, useTenant } from '@/entities/tenant'
import { DeleteTenantButton } from '@/features/delete-tenant'
import { ReactivateTenantButton } from '@/features/reactivate-tenant'
import { UpdateTenantForm } from '@/features/update-tenant'
import { ApiError, describeApiError } from '@/shared/api'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/Button'
import { EmptyState } from '@/shared/ui/EmptyState'
import { Skeleton } from '@/shared/ui/Skeleton'
import { leaveWithoutGuard } from '@/shared/lib/navigation-state'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Breadcrumbs } from '@/shared/ui/Breadcrumbs'
import { PageHeader } from '@/shared/ui/PageHeader'

export function EditTenantPage() {
  const { tenantId = '' } = useParams()
  const navigate = useNavigate()
  const tenant = useTenant(tenantId)

  useDocumentTitle(tenant.data ? `Editar ${tenant.data.display_name}` : 'Editar espacio de trabajo')

  function goToList() {
    void navigate('/admin/tenants', { state: leaveWithoutGuard })
  }

  return (
    <div className="mx-auto max-w-5xl">
      <Breadcrumbs
        items={[
          { label: 'Espacios de trabajo', to: '/admin/tenants' },
          { label: tenant.data?.display_name ?? 'Editar espacio de trabajo' },
        ]}
      />

      {tenant.isPending && <EditTenantSkeleton />}

      {tenant.isError && (
        <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
          <EmptyState
            icon={warningIcon}
            title={isNotFound(tenant.error) ? 'El espacio de trabajo no existe' : 'No se pudo cargar el espacio de trabajo'}
            description={
              isNotFound(tenant.error)
                ? 'Puede que la dirección esté mal escrita. Búscalo de nuevo en el listado.'
                : describeApiError(tenant.error)
            }
            action={
              isNotFound(tenant.error) ? (
                <Link to="/admin/tenants" className="text-sm font-medium text-indigo-600 hover:text-indigo-500">
                  Ver espacios de trabajo
                </Link>
              ) : (
                <Button variant="secondary" onClick={() => void tenant.refetch()} isLoading={tenant.isFetching}>
                  Reintentar
                </Button>
              )
            }
          />
        </div>
      )}

      {tenant.data && (
        <>
          <PageHeader
            eyebrow="Administración"
            title={tenant.data.display_name}
            badges={<TenantStatusBadge isActive={tenant.data.is_active} />}
            description="Edita los datos del espacio de trabajo y su estado."
          />

          <UpdateTenantForm key={tenant.data.id} tenant={tenant.data} />

          {tenant.data.is_active ? (
            <StatusZone
              tone="danger"
              title="Eliminar espacio de trabajo"
              description="Queda inactivo y sus usuarios pierden el acceso. La información se conserva y puedes reactivarlo después."
              action={<DeleteTenantButton tenant={tenant.data} appearance="standalone" onDeleted={goToList} />}
            />
          ) : (
            <StatusZone
              tone="inactive"
              title="Espacio de trabajo inactivo"
              description="Sus usuarios no pueden ingresar. Al reactivarlo recuperan el acceso con sus mismas credenciales."
              action={<ReactivateTenantButton tenant={tenant.data} />}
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

function EditTenantSkeleton() {
  return (
    <div role="status" aria-label="Cargando espacio de trabajo" className="space-y-6">
      <div className="space-y-2">
        <Skeleton className="h-4 w-28" />
        <Skeleton className="h-7 w-64" />
      </div>
      <div className="space-y-4 rounded-2xl border border-slate-200 bg-white p-8 shadow-sm">
        {Array.from({ length: 4 }, (_, index) => (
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

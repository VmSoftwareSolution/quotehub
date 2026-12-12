import type { ReactNode } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { isSessionEmail, useSession } from '@/entities/session'
import { UserStatusBadge, useTenantUser } from '@/entities/user'
import { DeleteUserButton } from '@/features/delete-user'
import { ReactivateUserButton } from '@/features/reactivate-user'
import { UpdateUserForm } from '@/features/update-user'
import { ApiError, describeApiError } from '@/shared/api'
import { cn } from '@/shared/lib/cn'
import { leaveWithoutGuard } from '@/shared/lib/navigation-state'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Breadcrumbs } from '@/shared/ui/Breadcrumbs'
import { Button } from '@/shared/ui/Button'
import { EmptyState } from '@/shared/ui/EmptyState'
import { PageHeader } from '@/shared/ui/PageHeader'
import { Skeleton } from '@/shared/ui/Skeleton'

export function EditUserPage() {
  const { tenantId = '', userId = '' } = useParams()
  const navigate = useNavigate()
  const session = useSession()
  const user = useTenantUser(tenantId, userId)
  const usersPath = `/workspaces/${tenantId}/users`
  const isSelf = user.data ? isSessionEmail(session, user.data.email) : false

  useDocumentTitle(user.data ? `Editar a ${user.data.full_name}` : 'Editar usuario')

  function goToList() {
    void navigate(usersPath, { state: leaveWithoutGuard })
  }

  return (
    <div className="mx-auto max-w-5xl">
      <Breadcrumbs items={[{ label: 'Usuarios', to: usersPath }, { label: user.data?.full_name ?? 'Editar usuario' }]} />

      {user.isPending && <EditUserSkeleton />}

      {user.isError && (
        <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
          <EmptyState
            icon={warningIcon}
            title={isNotFound(user.error) ? 'El usuario no existe' : 'No se pudo cargar el usuario'}
            description={
              isNotFound(user.error) ? 'Puede que la dirección esté mal escrita. Búscalo de nuevo en el listado.' : describeApiError(user.error)
            }
            action={
              isNotFound(user.error) ? (
                <Link to={usersPath} className="text-sm font-medium text-indigo-600 hover:text-indigo-500">
                  Ver usuarios
                </Link>
              ) : (
                <Button variant="secondary" onClick={() => void user.refetch()} isLoading={user.isFetching}>
                  Reintentar
                </Button>
              )
            }
          />
        </div>
      )}

      {user.data && (
        <>
          <PageHeader
            title={user.data.full_name}
            badges={<UserStatusBadge user={user.data} />}
            description="Edita los datos, el rol y el estado del usuario en este espacio de trabajo."
          />

          <UpdateUserForm key={user.data.id} tenantId={tenantId} user={user.data} isSelf={isSelf} backTo={usersPath} />

          {isSelf ? (
            <StatusZone
              tone="inactive"
              title="Tu propio usuario"
              description="No puedes desactivarte ni eliminarte. Si necesitas salir de este espacio de trabajo, pídeselo a otro administrador."
            />
          ) : user.data.is_active ? (
            <StatusZone
              tone="danger"
              title="Eliminar usuario"
              description="Queda inactivo y pierde el acceso a este espacio de trabajo. La información se conserva y puedes reactivarlo después."
              action={<DeleteUserButton tenantId={tenantId} user={user.data} appearance="standalone" onDeleted={goToList} />}
            />
          ) : (
            <StatusZone
              tone="inactive"
              title="Usuario inactivo"
              description="No puede ingresar a este espacio de trabajo. Al reactivarlo recupera el acceso con sus mismas credenciales."
              action={<ReactivateUserButton tenantId={tenantId} user={user.data} />}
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
  action?: ReactNode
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
      {action && <div className="shrink-0">{action}</div>}
    </section>
  )
}

function isNotFound(error: unknown): boolean {
  return error instanceof ApiError && error.status === 404
}

function EditUserSkeleton() {
  return (
    <div role="status" aria-label="Cargando usuario" className="space-y-6">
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

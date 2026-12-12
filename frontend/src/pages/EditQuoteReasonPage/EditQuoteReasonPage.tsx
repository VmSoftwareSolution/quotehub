import type { ReactNode } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { QuoteReasonAbbreviation, QuoteReasonStatusBadge, useQuoteReason } from '@/entities/quote-reason'
import { DeleteQuoteReasonButton } from '@/features/delete-quote-reason'
import { ReactivateQuoteReasonButton } from '@/features/reactivate-quote-reason'
import { UpdateQuoteReasonForm } from '@/features/update-quote-reason'
import { ApiError, describeApiError } from '@/shared/api'
import { cn } from '@/shared/lib/cn'
import { leaveWithoutGuard } from '@/shared/lib/navigation-state'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Breadcrumbs } from '@/shared/ui/Breadcrumbs'
import { Button } from '@/shared/ui/Button'
import { EmptyState } from '@/shared/ui/EmptyState'
import { PageHeader } from '@/shared/ui/PageHeader'
import { Skeleton } from '@/shared/ui/Skeleton'

export function EditQuoteReasonPage() {
  const { tenantId = '', quoteReasonId = '' } = useParams()
  const navigate = useNavigate()
  const quoteReason = useQuoteReason(tenantId, quoteReasonId)
  const quoteReasonsPath = `/workspaces/${tenantId}/quote-reasons`

  useDocumentTitle(quoteReason.data ? `Editar motivo ${quoteReason.data.name}` : 'Editar motivo')

  function goToList() {
    void navigate(quoteReasonsPath, { state: leaveWithoutGuard })
  }

  return (
    <div className="mx-auto max-w-5xl">
      <Breadcrumbs
        items={[{ label: 'Motivos de cotización', to: quoteReasonsPath }, { label: quoteReason.data?.name ?? 'Editar motivo' }]}
      />

      {quoteReason.isPending && <EditQuoteReasonSkeleton />}

      {quoteReason.isError && (
        <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
          <EmptyState
            icon={warningIcon}
            title={isNotFound(quoteReason.error) ? 'El motivo no existe' : 'No se pudo cargar el motivo'}
            description={
              isNotFound(quoteReason.error)
                ? 'Puede que la dirección esté mal escrita. Búscalo de nuevo en el listado.'
                : describeApiError(quoteReason.error)
            }
            action={
              isNotFound(quoteReason.error) ? (
                <Link to={quoteReasonsPath} className="text-sm font-medium text-indigo-600 hover:text-indigo-500">
                  Ver motivos
                </Link>
              ) : (
                <Button variant="secondary" onClick={() => void quoteReason.refetch()} isLoading={quoteReason.isFetching}>
                  Reintentar
                </Button>
              )
            }
          />
        </div>
      )}

      {quoteReason.data && (
        <>
          <PageHeader
            title={quoteReason.data.name}
            badges={
              <>
                <QuoteReasonAbbreviation abbreviation={quoteReason.data.abbreviation} />
                <QuoteReasonStatusBadge quoteReason={quoteReason.data} />
              </>
            }
            description="Edita el nombre, la abreviación y la descripción del motivo."
          />

          <UpdateQuoteReasonForm key={quoteReason.data.id} tenantId={tenantId} quoteReason={quoteReason.data} backTo={quoteReasonsPath} />

          {quoteReason.data.is_active ? (
            <StatusZone
              tone="danger"
              title="Eliminar motivo"
              description="Queda inactivo y no se podrá usar en nuevas cotizaciones. La información se conserva y puedes reactivarlo después."
              action={
                <DeleteQuoteReasonButton tenantId={tenantId} quoteReason={quoteReason.data} appearance="standalone" onDeleted={goToList} />
              }
            />
          ) : (
            <StatusZone
              tone="inactive"
              title="Motivo inactivo"
              description="No está disponible para nuevas cotizaciones. Al reactivarlo vuelve a aparecer con su misma abreviación."
              action={<ReactivateQuoteReasonButton tenantId={tenantId} quoteReason={quoteReason.data} />}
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

function EditQuoteReasonSkeleton() {
  return (
    <div role="status" aria-label="Cargando motivo" className="space-y-6">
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

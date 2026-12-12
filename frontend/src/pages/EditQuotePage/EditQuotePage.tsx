import { Link, useNavigate, useParams } from 'react-router'
import { formatQuoteNumber, QuoteStatusBadge, useQuote } from '@/entities/quote'
import { UpdateQuoteForm } from '@/features/update-quote'
import { ApiError, describeApiError } from '@/shared/api'
import { leaveWithoutGuard } from '@/shared/lib/navigation-state'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Breadcrumbs } from '@/shared/ui/Breadcrumbs'
import { Button } from '@/shared/ui/Button'
import { EmptyState } from '@/shared/ui/EmptyState'
import { PageHeader } from '@/shared/ui/PageHeader'
import { Skeleton } from '@/shared/ui/Skeleton'

const linkClassName = 'text-sm font-medium text-indigo-600 hover:text-indigo-500'

export function EditQuotePage() {
  const { tenantId = '', quoteId = '' } = useParams()
  const navigate = useNavigate()
  const quote = useQuote(tenantId, quoteId)
  const quotesPath = `/workspaces/${tenantId}/quotes`
  const detailPath = `${quotesPath}/${quoteId}`
  const numberLabel = quote.data ? `N.º ${formatQuoteNumber(quote.data.number)}` : 'Cuenta de cobro'

  useDocumentTitle(quote.data ? `Editar cuenta de cobro ${numberLabel}` : 'Editar cuenta de cobro')

  return (
    <div className="mx-auto max-w-5xl">
      <Breadcrumbs items={[{ label: 'Cuentas de cobro', to: quotesPath }, { label: numberLabel, to: detailPath }, { label: 'Editar' }]} />

      {quote.isPending && (
        <div role="status" aria-label="Cargando cuenta de cobro" className="space-y-4 rounded-2xl border border-slate-200 bg-white p-8 shadow-sm">
          {Array.from({ length: 6 }, (_, index) => (
            <Skeleton key={index} className="h-10 w-full" />
          ))}
        </div>
      )}

      {quote.isError && (
        <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
          <EmptyState
            icon={warningIcon}
            title={isNotFound(quote.error) ? 'La cuenta de cobro no existe' : 'No se pudo cargar la cuenta de cobro'}
            description={isNotFound(quote.error) ? 'Puede que la dirección esté mal escrita. Búscala de nuevo en el listado.' : describeApiError(quote.error)}
            action={
              isNotFound(quote.error) ? (
                <Link to={quotesPath} className={linkClassName}>
                  Ver cuentas de cobro
                </Link>
              ) : (
                <Button variant="secondary" onClick={() => void quote.refetch()} isLoading={quote.isFetching}>
                  Reintentar
                </Button>
              )
            }
          />
        </div>
      )}

      {quote.data && (
        <>
          <PageHeader
            title={`Editar cuenta de cobro ${numberLabel}`}
            badges={<QuoteStatusBadge status={quote.data.status} />}
            description="Solo se puede editar mientras está Creada o En revisión. Al aprobarla queda congelada."
          />
          {quote.data.can_edit ? (
            <UpdateQuoteForm
              key={`${quote.data.id}-${quote.data.version}`}
              tenantId={tenantId}
              quote={quote.data}
              backTo={detailPath}
              onSaved={() => void navigate(detailPath, { state: leaveWithoutGuard })}
            />
          ) : (
            <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
              <EmptyState
                icon={lockIcon}
                title="Esta cuenta de cobro ya no se puede editar"
                description="Su estado actual no permite cambios en el contenido. Revisa su detalle para ver las acciones disponibles."
                action={
                  <Link to={detailPath} className={linkClassName}>
                    Ir al detalle
                  </Link>
                }
              />
            </div>
          )}
        </>
      )}
    </div>
  )
}

function isNotFound(error: unknown): boolean {
  return error instanceof ApiError && error.status === 404
}

const warningIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6 text-red-500">
    <path fillRule="evenodd" d="M8.49 2.87c.66-1.16 2.36-1.16 3.02 0l6.28 11.04c.66 1.16-.18 2.59-1.51 2.59H3.72c-1.33 0-2.17-1.43-1.51-2.59L8.49 2.87ZM10 6a.75.75 0 0 1 .75.75v3.5a.75.75 0 0 1-1.5 0v-3.5A.75.75 0 0 1 10 6Zm0 9a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z" clipRule="evenodd" />
  </svg>
)

const lockIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6">
    <path fillRule="evenodd" d="M10 1a4.5 4.5 0 0 0-4.5 4.5V9H5a2 2 0 0 0-2 2v6a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2v-6a2 2 0 0 0-2-2h-.5V5.5A4.5 4.5 0 0 0 10 1Zm3 8V5.5a3 3 0 1 0-6 0V9h6Z" clipRule="evenodd" />
  </svg>
)

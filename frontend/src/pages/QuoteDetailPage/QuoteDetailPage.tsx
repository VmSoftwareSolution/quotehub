import { useState, type ReactNode } from 'react'
import { Link, useParams } from 'react-router'
import { PaymentsPanel } from '@/entities/payment'
import {
  formatQuoteNumber,
  QuoteConcurrencyAlert,
  QuotePreviewPages,
  QuoteStatusBadge,
  QuoteStatusHistory,
  QuoteStatusStepper,
  QuoteSummary,
  useQuote,
  type QuoteDetail,
} from '@/entities/quote'
import { useApproveQuoteAction } from '@/features/approve-quote'
import { useQuoteStatusActions } from '@/features/change-quote-status'
import { useQuotePdfActions } from '@/features/download-quote-pdf'
import { useRegisterPaymentAction } from '@/features/register-payment'
import { usePaymentAttachmentViewer } from '@/features/view-payment-attachment'
import { ApiError, describeApiError } from '@/shared/api'
import { cn } from '@/shared/lib/cn'
import { formatCurrency } from '@/shared/lib/format-currency'
import { formatIsoDate } from '@/shared/lib/local-date'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Breadcrumbs } from '@/shared/ui/Breadcrumbs'
import { Button } from '@/shared/ui/Button'
import { EmptyState } from '@/shared/ui/EmptyState'
import { PageHeader } from '@/shared/ui/PageHeader'
import { Skeleton } from '@/shared/ui/Skeleton'
import { QuoteActionBar } from './QuoteActionBar'
import { sortQuoteActions, type QuoteAction } from './quote-actions'

export function QuoteDetailPage() {
  const { tenantId = '', quoteId = '' } = useParams()
  const quote = useQuote(tenantId, quoteId)
  const quotesPath = `/workspaces/${tenantId}/quotes`
  const numberLabel = quote.data ? `N.º ${formatQuoteNumber(quote.data.number)}` : 'Cuenta de cobro'

  useDocumentTitle(quote.data ? `Cuenta de cobro ${numberLabel}` : 'Cuenta de cobro')

  return (
    <div>
      <Breadcrumbs items={[{ label: 'Cuentas de cobro', to: quotesPath }, { label: numberLabel }]} />

      {quote.isPending && <QuoteDetailSkeleton />}

      {quote.isError && (
        <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
          <EmptyState
            icon={warningIcon}
            title={isNotFound(quote.error) ? 'La cuenta de cobro no existe' : 'No se pudo cargar la cuenta de cobro'}
            description={isNotFound(quote.error) ? 'Puede que la dirección esté mal escrita. Búscala de nuevo en el listado.' : describeApiError(quote.error)}
            action={
              isNotFound(quote.error) ? (
                <Link to={quotesPath} className="text-sm font-medium text-indigo-600 hover:text-indigo-500">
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

      {quote.data && <QuoteDetailView tenantId={tenantId} quote={quote.data} onReload={() => quote.refetch()} />}
    </div>
  )
}

interface QuoteDetailViewProps {
  tenantId: string
  quote: QuoteDetail
  onReload: () => Promise<unknown>
}

function QuoteDetailView({ tenantId, quote, onReload }: QuoteDetailViewProps) {
  const [hasConcurrencyConflict, setHasConcurrencyConflict] = useState(false)
  const [isReloading, setIsReloading] = useState(false)
  const onConcurrencyConflict = () => setHasConcurrencyConflict(true)
  const statusActions = useQuoteStatusActions({ tenantId, quote, onConcurrencyConflict })
  const approveAction = useApproveQuoteAction({ tenantId, quote, onConcurrencyConflict })
  const pdfActions = useQuotePdfActions({ tenantId, quote, onConcurrencyConflict })
  const paymentAction = useRegisterPaymentAction({ tenantId, quote, onConcurrencyConflict })
  const attachmentViewer = usePaymentAttachmentViewer(tenantId, quote.id)

  async function reload() {
    setIsReloading(true)
    try {
      await onReload()
      setHasConcurrencyConflict(false)
    } finally {
      setIsReloading(false)
    }
  }

  const actions: QuoteAction[] = sortQuoteActions([
    ...statusActions.actions,
    ...(approveAction.action ? [approveAction.action] : []),
    ...pdfActions.actions,
    ...(paymentAction.action ? [paymentAction.action] : []),
  ])
  const approvalHint =
    quote.status === 'in_review' && !quote.can_approve
      ? 'Un administrador o supervisor del espacio de trabajo debe aprobarla. Después podrás descargar el PDF.'
      : null
  const editPath = quote.can_edit ? `/workspaces/${tenantId}/quotes/${quote.id}/edit` : null
  const actionBar = (layout: 'row' | 'stack') => (
    <QuoteActionBar actions={actions} editPath={editPath} disabled={hasConcurrencyConflict} hint={approvalHint} layout={layout} />
  )

  return (
    <>
      <PageHeader
        title={`Cuenta de cobro N.º ${formatQuoteNumber(quote.number)}`}
        badges={<QuoteStatusBadge status={quote.status} />}
        description={`${quote.client.name} · ${formatCurrency(quote.amount)} · ${formatIsoDate(quote.issue_date, 'long')}`}
      />

      <div className="space-y-6">
        {hasConcurrencyConflict && <QuoteConcurrencyAlert onReload={() => void reload()} isReloading={isReloading} />}

        {quote.can_preview ? (
          <div className="grid gap-6 lg:grid-cols-[minmax(0,1fr)_20rem] xl:grid-cols-[minmax(0,1fr)_22rem]">
            <div className="space-y-6 lg:order-2 lg:sticky lg:top-24 lg:self-start">
              {actionBar('stack')}
              <Panel title="Estado">
                <QuoteStatusStepper status={quote.status} history={quote.status_history} orientation="vertical" />
              </Panel>
              <Panel title="Historial de estados">
                <QuoteStatusHistory history={quote.status_history} />
              </Panel>
            </div>
            <Panel title="Vista previa" className="lg:order-1">
              <QuotePreviewPages
                tenantId={tenantId}
                quoteId={quote.id}
                version={quote.version}
                className="h-[70vh] lg:h-[calc(100vh-14rem)] lg:min-h-[32rem]"
              />
            </Panel>
          </div>
        ) : (
          <>
            {actionBar('row')}

            <Panel title="Estado">
              <QuoteStatusStepper status={quote.status} history={quote.status_history} />
            </Panel>

            <div className="grid gap-6 lg:grid-cols-3">
              <Panel title="Documento" className="lg:col-span-2">
                <QuoteSummary quote={quote} />
              </Panel>
              <div className="space-y-6">
                <Panel title="Pagos">
                  <PaymentsPanel
                    amount={quote.amount}
                    paidAmount={quote.paid_amount}
                    balance={quote.balance}
                    payments={quote.payments}
                    onOpenAttachment={attachmentViewer.open}
                    action={
                      paymentAction.action && (
                        <Button variant="secondary" className="w-full" onClick={paymentAction.action.onSelect} disabled={hasConcurrencyConflict}>
                          {paymentAction.action.label}
                        </Button>
                      )
                    }
                  />
                </Panel>
                <Panel title="Historial de estados">
                  <QuoteStatusHistory history={quote.status_history} />
                </Panel>
              </div>
            </div>
          </>
        )}
      </div>

      {statusActions.dialog}
      {approveAction.dialog}
      {paymentAction.dialog}
      {attachmentViewer.dialog}
    </>
  )
}

function Panel({ title, className, children }: { title: string; className?: string; children: ReactNode }) {
  return (
    <section aria-label={title} className={cn('rounded-2xl border border-slate-200 bg-white p-5 shadow-sm sm:p-6', className)}>
      <h2 className="mb-4 text-base font-semibold text-slate-900">{title}</h2>
      {children}
    </section>
  )
}

function isNotFound(error: unknown): boolean {
  return error instanceof ApiError && error.status === 404
}

function QuoteDetailSkeleton() {
  return (
    <div role="status" aria-label="Cargando cuenta de cobro" className="space-y-6">
      <div className="space-y-2">
        <Skeleton className="h-7 w-72" />
        <Skeleton className="h-4 w-48" />
      </div>
      <Skeleton className="h-16 w-full rounded-2xl" />
      <Skeleton className="h-28 w-full rounded-2xl" />
      <div className="grid gap-6 lg:grid-cols-3">
        <Skeleton className="h-80 rounded-2xl lg:col-span-2" />
        <Skeleton className="h-80 rounded-2xl" />
      </div>
    </div>
  )
}

const warningIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6 text-red-500">
    <path fillRule="evenodd" d="M8.49 2.87c.66-1.16 2.36-1.16 3.02 0l6.28 11.04c.66 1.16-.18 2.59-1.51 2.59H3.72c-1.33 0-2.17-1.43-1.51-2.59L8.49 2.87ZM10 6a.75.75 0 0 1 .75.75v3.5a.75.75 0 0 1-1.5 0v-3.5A.75.75 0 0 1 10 6Zm0 9a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z" clipRule="evenodd" />
  </svg>
)

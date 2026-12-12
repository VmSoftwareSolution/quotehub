import type { ReactNode } from 'react'
import { formatCurrency } from '@/shared/lib/format-currency'
import { formatDocumentNumber } from '@/shared/lib/identity-document'
import { formatIsoDate } from '@/shared/lib/local-date'
import type { QuoteDetail } from '../model/types'
import { QuoteReasonTag } from './QuoteParts'

export function QuoteSummary({ quote }: { quote: QuoteDetail }) {
  const period =
    quote.period_start && quote.period_end ? `Del ${formatIsoDate(quote.period_start, 'long')} al ${formatIsoDate(quote.period_end, 'long')}` : 'No aplica'

  return (
    <div className="space-y-6">
      <div className="rounded-xl bg-slate-50 p-4 ring-1 ring-inset ring-slate-200">
        <p className="text-xs font-medium uppercase tracking-wide text-slate-500">Valor a cobrar</p>
        <p className="mt-1 text-2xl font-semibold tracking-tight tabular-nums text-slate-900">{formatCurrency(quote.amount)}</p>
        <p className="mt-1 text-sm text-slate-600 first-letter:uppercase">{quote.amount_in_words}</p>
      </div>

      <dl className="grid gap-5 sm:grid-cols-2">
        <SummaryItem label="Cliente">
          <span className="font-medium text-slate-900">{quote.client.name}</span>
          <span className="block text-xs text-slate-500">
            {quote.client.document_type.toUpperCase()} {formatDocumentNumber(quote.client.document_number, quote.client.verification_digit)} ·{' '}
            {quote.client.city}
          </span>
        </SummaryItem>
        <SummaryItem label="Motivo">
          <span className="inline-flex items-center gap-2">
            <QuoteReasonTag abbreviation={quote.quote_reason.abbreviation} name={quote.quote_reason.name} />
            {quote.quote_reason.name}
          </span>
        </SummaryItem>
        <SummaryItem label="Ciudad y fecha de emisión">
          {quote.issue_city}, {formatIsoDate(quote.issue_date, 'long')}
        </SummaryItem>
        <SummaryItem label="Contrato / Orden N.º">{quote.contract_reference ?? 'No aplica'}</SummaryItem>
        <SummaryItem label="Periodo" wide>
          {period}
        </SummaryItem>
        <SummaryItem label="Por concepto de" wide>
          <span className="whitespace-pre-line">{quote.description}</span>
        </SummaryItem>
      </dl>
    </div>
  )
}

function SummaryItem({ label, wide = false, children }: { label: string; wide?: boolean; children: ReactNode }) {
  return (
    <div className={wide ? 'sm:col-span-2' : undefined}>
      <dt className="text-xs font-medium uppercase tracking-wide text-slate-500">{label}</dt>
      <dd className="mt-1 text-sm break-words text-slate-800">{children}</dd>
    </div>
  )
}

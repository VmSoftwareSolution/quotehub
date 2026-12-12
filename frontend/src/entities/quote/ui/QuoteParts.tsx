import { Badge } from '@/shared/ui/Badge'
import { formatCurrency } from '@/shared/lib/format-currency'
import { formatIsoDate } from '@/shared/lib/local-date'
import { formatQuoteNumber } from '../lib/format-quote-number'
import { quoteStatusLabels, quoteStatusTones, type QuoteStatus } from '../model/types'

export function QuoteStatusBadge({ status }: { status: QuoteStatus }) {
  return (
    <Badge tone={quoteStatusTones[status]} withDot>
      {quoteStatusLabels[status]}
    </Badge>
  )
}

export function QuoteNumber({ number }: { number: number }) {
  return (
    <span className="font-mono text-sm font-semibold tabular-nums text-slate-900">
      <span className="sr-only">Número </span>
      {formatQuoteNumber(number)}
    </span>
  )
}

export function QuoteReasonTag({ abbreviation, name }: { abbreviation: string; name: string }) {
  return (
    <span
      className="inline-grid h-6 min-w-8 place-items-center rounded-md bg-indigo-50 px-1.5 font-mono text-xs font-semibold tracking-widest text-indigo-700 ring-1 ring-inset ring-indigo-600/15"
      title={name}
    >
      {abbreviation}
    </span>
  )
}

export function QuoteAmount({ amount, className }: { amount: number; className?: string }) {
  return <span className={className ?? 'whitespace-nowrap tabular-nums text-slate-900'}>{formatCurrency(amount)}</span>
}

export function QuoteIssueDate({ issueDate }: { issueDate: string }) {
  return (
    <time dateTime={issueDate} className="whitespace-nowrap text-slate-600">
      {formatIsoDate(issueDate)}
    </time>
  )
}

import { Badge } from '@/shared/ui/Badge'
import type { QuoteReason } from '../model/types'

const dateFormat = new Intl.DateTimeFormat('es-CO', { dateStyle: 'medium' })
const dateTimeFormat = new Intl.DateTimeFormat('es-CO', { dateStyle: 'full', timeStyle: 'short' })

export function QuoteReasonAbbreviation({ abbreviation }: { abbreviation: string }) {
  return (
    <span
      className="inline-grid h-7 min-w-9 place-items-center rounded-md bg-indigo-50 px-1.5 font-mono text-sm font-semibold tracking-widest text-indigo-700 ring-1 ring-inset ring-indigo-600/15"
      title={`Abreviación ${abbreviation}`}
    >
      {abbreviation}
    </span>
  )
}

export function QuoteReasonIdentity({ quoteReason }: { quoteReason: Pick<QuoteReason, 'name' | 'description'> }) {
  return (
    <div className="min-w-0">
      <p className="truncate font-medium text-slate-900" title={quoteReason.name}>
        {quoteReason.name}
      </p>
      <p className="line-clamp-2 text-xs text-slate-500" title={quoteReason.description}>
        {quoteReason.description}
      </p>
    </div>
  )
}

export function QuoteReasonStatusBadge({ quoteReason }: { quoteReason: Pick<QuoteReason, 'is_active'> }) {
  return quoteReason.is_active ? (
    <Badge tone="emerald" withDot>
      Activo
    </Badge>
  ) : (
    <Badge tone="slate" withDot>
      Inactivo
    </Badge>
  )
}

export function QuoteReasonCreatedAt({ createdAt }: { createdAt: string }) {
  const date = new Date(createdAt)
  return (
    <time dateTime={createdAt} title={dateTimeFormat.format(date)} className="whitespace-nowrap text-slate-500">
      {dateFormat.format(date)}
    </time>
  )
}

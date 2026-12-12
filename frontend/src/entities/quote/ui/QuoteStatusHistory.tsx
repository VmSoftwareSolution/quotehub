import { formatDateTime } from '@/shared/lib/local-date'
import { quoteStatusLabels, type QuoteStatusChange } from '../model/types'
import { QuoteStatusBadge } from './QuoteParts'

export function QuoteStatusHistory({ history }: { history: readonly QuoteStatusChange[] }) {
  const entries = [...history].reverse()

  if (entries.length === 0) {
    return <p className="text-sm text-slate-500">Aún no hay cambios de estado.</p>
  }

  return (
    <ol className="space-y-5">
      {entries.map((change, index) => (
        <li key={`${change.changed_at}-${index}`} className="relative flex gap-3">
          {index < entries.length - 1 && <span aria-hidden="true" className="absolute top-6 bottom-[-1.25rem] left-[0.4375rem] w-px bg-slate-200" />}
          <span aria-hidden="true" className="mt-1.5 size-3.5 shrink-0 rounded-full border-2 border-indigo-500 bg-white" />
          <div className="min-w-0 flex-1 text-sm">
            <div className="flex flex-wrap items-center gap-2">
              {change.from_status === null ? (
                <span className="font-medium text-slate-900">Cuenta de cobro creada</span>
              ) : (
                <span className="flex flex-wrap items-center gap-1.5 text-slate-600">
                  <span className="sr-only">Cambió de {quoteStatusLabels[change.from_status]} a</span>
                  <span aria-hidden="true">{quoteStatusLabels[change.from_status]} →</span>
                  <QuoteStatusBadge status={change.to_status} />
                </span>
              )}
            </div>
            <p className="mt-0.5 text-xs text-slate-500">
              {change.changed_by} · <time dateTime={change.changed_at}>{formatDateTime(change.changed_at)}</time>
            </p>
            {change.note && <p className="mt-1.5 rounded-lg bg-slate-50 px-3 py-2 text-slate-700 ring-1 ring-inset ring-slate-200">{change.note}</p>}
          </div>
        </li>
      ))}
    </ol>
  )
}

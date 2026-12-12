import type { ReactNode } from 'react'
import type { QuoteReason } from '../model/types'
import { QuoteReasonAbbreviation, QuoteReasonCreatedAt, QuoteReasonIdentity, QuoteReasonStatusBadge } from './QuoteReasonParts'

interface QuoteReasonCardListProps {
  quoteReasons: QuoteReason[]
  renderActions: (quoteReason: QuoteReason) => ReactNode
}

export function QuoteReasonCardList({ quoteReasons, renderActions }: QuoteReasonCardListProps) {
  return (
    <ul className="divide-y divide-slate-100">
      {quoteReasons.map((quoteReason) => (
        <li key={quoteReason.id} className="space-y-3 p-4">
          <div className="flex items-start gap-3">
            <QuoteReasonAbbreviation abbreviation={quoteReason.abbreviation} />
            <div className="min-w-0 flex-1">
              <QuoteReasonIdentity quoteReason={quoteReason} />
            </div>
            <QuoteReasonStatusBadge quoteReason={quoteReason} />
          </div>
          <div className="flex items-center justify-between gap-2 border-t border-slate-100 pt-2 text-xs">
            <QuoteReasonCreatedAt createdAt={quoteReason.created_at} />
            <div className="flex items-center gap-1">{renderActions(quoteReason)}</div>
          </div>
        </li>
      ))}
    </ul>
  )
}

import { Link } from 'react-router'
import { formatQuoteNumber } from '../lib/format-quote-number'
import type { Quote } from '../model/types'
import { QuoteAmount, QuoteIssueDate, QuoteNumber, QuoteReasonTag, QuoteStatusBadge } from './QuoteParts'

interface QuoteCardListProps {
  quotes: Quote[]
  detailPath: (quote: Quote) => string
}

export function QuoteCardList({ quotes, detailPath }: QuoteCardListProps) {
  return (
    <ul className="divide-y divide-slate-100">
      {quotes.map((quote) => (
        <li key={quote.id}>
          <Link
            to={detailPath(quote)}
            className="block space-y-3 p-4 transition-colors hover:bg-slate-50/70 focus-visible:outline-2 focus-visible:-outline-offset-2 focus-visible:outline-indigo-600"
            aria-label={`Ver la cuenta de cobro ${formatQuoteNumber(quote.number)} de ${quote.client_name}`}
          >
            <div className="flex items-start justify-between gap-3">
              <div className="flex min-w-0 items-center gap-2">
                <QuoteNumber number={quote.number} />
                <QuoteReasonTag abbreviation={quote.quote_reason_abbreviation} name={quote.quote_reason_name} />
              </div>
              <QuoteStatusBadge status={quote.status} />
            </div>
            <p className="truncate font-medium text-slate-900">{quote.client_name}</p>
            <div className="flex items-end justify-between gap-2 text-xs">
              <QuoteIssueDate issueDate={quote.issue_date} />
              <div className="text-right">
                <QuoteAmount amount={quote.amount} className="block text-sm font-semibold tabular-nums text-slate-900" />
                {quote.paid_amount > 0 && quote.balance > 0 && (
                  <span className="text-slate-500">
                    Saldo <QuoteAmount amount={quote.balance} className="tabular-nums" />
                  </span>
                )}
              </div>
            </div>
          </Link>
        </li>
      ))}
    </ul>
  )
}

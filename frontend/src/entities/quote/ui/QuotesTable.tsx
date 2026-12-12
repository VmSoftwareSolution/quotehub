import { Link } from 'react-router'
import type { Sort } from '@/shared/api'
import { cn } from '@/shared/lib/cn'
import { SortableHeader } from '@/shared/ui/SortableHeader'
import { formatQuoteNumber } from '../lib/format-quote-number'
import type { Quote, QuoteSortField } from '../model/types'
import { QuoteAmount, QuoteIssueDate, QuoteNumber, QuoteReasonTag, QuoteStatusBadge } from './QuoteParts'

interface QuotesTableProps {
  quotes: Quote[]
  sort: Sort<QuoteSortField>
  onSort: (field: QuoteSortField) => void
  detailPath: (quote: Quote) => string
}

export function QuotesTable({ quotes, sort, onSort, detailPath }: QuotesTableProps) {
  const header = (field: QuoteSortField, label: string) => (
    <SortableHeader label={label} isActive={sort.sortBy === field} sortOrder={sort.sortOrder} onSort={() => onSort(field)} />
  )

  return (
    <table className="w-full table-fixed text-sm">
      <colgroup>
        <col className="w-[9%]" />
        <col className="w-[27%]" />
        <col className="w-[9%]" />
        <col className="w-[13%]" />
        <col className="w-[14%]" />
        <col className="w-[13%]" />
        <col className="w-[15%]" />
      </colgroup>
      <thead className="border-b border-slate-200 bg-slate-50/80 text-left text-xs font-medium uppercase tracking-wide text-slate-500">
        <tr>
          {header('number', 'N.º')}
          {header('client', 'Cliente')}
          <th scope="col" className="px-4 py-3">
            Motivo
          </th>
          {header('issue_date', 'Fecha')}
          {header('amount', 'Valor')}
          <th scope="col" className="px-4 py-3">
            Saldo
          </th>
          {header('status', 'Estado')}
        </tr>
      </thead>
      <tbody className="divide-y divide-slate-100">
        {quotes.map((quote) => (
          <tr key={quote.id} className="relative transition-colors hover:bg-slate-50/70">
            <td className="px-4 py-3">
              <Link
                to={detailPath(quote)}
                className="after:absolute after:inset-0 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600"
                aria-label={`Ver la cuenta de cobro ${formatQuoteNumber(quote.number)} de ${quote.client_name}`}
              >
                <QuoteNumber number={quote.number} />
              </Link>
            </td>
            <td className="truncate px-4 py-3 font-medium text-slate-900" title={quote.client_name}>
              {quote.client_name}
            </td>
            <td className="px-4 py-3">
              <QuoteReasonTag abbreviation={quote.quote_reason_abbreviation} name={quote.quote_reason_name} />
            </td>
            <td className="px-4 py-3">
              <QuoteIssueDate issueDate={quote.issue_date} />
            </td>
            <td className="px-4 py-3">
              <QuoteAmount amount={quote.amount} />
            </td>
            <td className="px-4 py-3">
              <QuoteAmount
                amount={quote.balance}
                className={cn('whitespace-nowrap tabular-nums', quote.balance > 0 && quote.status !== 'cancelled' ? 'text-slate-700' : 'text-slate-400')}
              />
            </td>
            <td className="px-4 py-3">
              <QuoteStatusBadge status={quote.status} />
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}

import type { ReactNode } from 'react'
import type { Sort } from '@/shared/api'
import { SortableHeader } from '@/shared/ui/SortableHeader'
import type { QuoteReason, QuoteReasonSortField } from '../model/types'
import { QuoteReasonAbbreviation, QuoteReasonCreatedAt, QuoteReasonIdentity, QuoteReasonStatusBadge } from './QuoteReasonParts'

interface QuoteReasonsTableProps {
  quoteReasons: QuoteReason[]
  sort: Sort<QuoteReasonSortField>
  onSort: (field: QuoteReasonSortField) => void
  renderActions: (quoteReason: QuoteReason) => ReactNode
}

export function QuoteReasonsTable({ quoteReasons, sort, onSort, renderActions }: QuoteReasonsTableProps) {
  const header = (field: QuoteReasonSortField, label: string) => (
    <SortableHeader label={label} isActive={sort.sortBy === field} sortOrder={sort.sortOrder} onSort={() => onSort(field)} />
  )

  return (
    <table className="w-full table-fixed text-sm">
      <colgroup>
        <col className="w-[14%]" />
        <col className="w-[44%]" />
        <col className="w-[13%]" />
        <col className="w-[13%]" />
        <col className="w-[16%]" />
      </colgroup>
      <thead className="border-b border-slate-200 bg-slate-50/80 text-left text-xs font-medium uppercase tracking-wide text-slate-500">
        <tr>
          {header('abbreviation', 'Abreviación')}
          {header('name', 'Motivo')}
          {header('status', 'Estado')}
          {header('created_at', 'Creado')}
          <th scope="col" className="px-4 py-3">
            <span className="sr-only">Acciones</span>
          </th>
        </tr>
      </thead>
      <tbody className="divide-y divide-slate-100">
        {quoteReasons.map((quoteReason) => (
          <tr key={quoteReason.id} className="transition-colors hover:bg-slate-50/70">
            <td className="px-4 py-3">
              <QuoteReasonAbbreviation abbreviation={quoteReason.abbreviation} />
            </td>
            <td className="px-4 py-3">
              <QuoteReasonIdentity quoteReason={quoteReason} />
            </td>
            <td className="px-4 py-3">
              <QuoteReasonStatusBadge quoteReason={quoteReason} />
            </td>
            <td className="px-4 py-3">
              <QuoteReasonCreatedAt createdAt={quoteReason.created_at} />
            </td>
            <td className="px-4 py-3">
              <div className="flex items-center justify-end gap-1">{renderActions(quoteReason)}</div>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}

import { quoteStatusLabels, type QuoteListFilter } from '@/entities/quote'
import { formatCurrency } from '@/shared/lib/format-currency'
import { formatIsoDate } from '@/shared/lib/local-date'

export interface ActiveFilter {
  id: string
  label: string
  reset: Partial<QuoteListFilter>
}

function describeDates(from: string, to: string): string {
  if (from && to) {
    return from === to ? `Emitida el ${formatIsoDate(from)}` : `Del ${formatIsoDate(from)} al ${formatIsoDate(to)}`
  }
  return from ? `Desde el ${formatIsoDate(from)}` : `Hasta el ${formatIsoDate(to)}`
}

function describeAmounts(min: number | null, max: number | null): string {
  if (min !== null && max !== null) {
    return min === max ? `Valor ${formatCurrency(min)}` : `Valor entre ${formatCurrency(min)} y ${formatCurrency(max)}`
  }
  return min !== null ? `Valor desde ${formatCurrency(min)}` : `Valor hasta ${formatCurrency(max ?? 0)}`
}

export function describeActiveFilters(filter: QuoteListFilter, quoteReasonLabel: (id: string) => string | undefined): ActiveFilter[] {
  const active: ActiveFilter[] = []
  if (filter.search) {
    active.push({ id: 'search', label: `“${filter.search}”`, reset: { search: '' } })
  }
  if (filter.status !== null) {
    active.push({ id: 'status', label: `Estado: ${quoteStatusLabels[filter.status]}`, reset: { status: null } })
  }
  if (filter.issuedFrom || filter.issuedTo) {
    active.push({ id: 'dates', label: describeDates(filter.issuedFrom, filter.issuedTo), reset: { issuedFrom: '', issuedTo: '' } })
  }
  if (filter.amountMin !== null || filter.amountMax !== null) {
    active.push({ id: 'amounts', label: describeAmounts(filter.amountMin, filter.amountMax), reset: { amountMin: null, amountMax: null } })
  }
  if (filter.quoteReasonId !== null) {
    active.push({
      id: 'reason',
      label: `Concepto: ${quoteReasonLabel(filter.quoteReasonId) ?? 'seleccionado'}`,
      reset: { quoteReasonId: null },
    })
  }
  return active
}

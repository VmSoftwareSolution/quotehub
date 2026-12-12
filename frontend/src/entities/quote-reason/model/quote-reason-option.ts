import type { QuoteReasonListFilter } from '../api/quote-reason-queries'
import type { QuoteReason } from './types'

export interface QuoteReasonOption {
  id: string
  label: string
}

export const activeQuoteReasonsFilter: QuoteReasonListFilter = {
  page: 1,
  pageSize: 100,
  search: '',
  isActive: true,
  sortBy: 'name',
  sortOrder: 'asc',
}

export function toQuoteReasonOption(quoteReason: Pick<QuoteReason, 'id' | 'name' | 'abbreviation'>): QuoteReasonOption {
  return { id: quoteReason.id, label: `${quoteReason.abbreviation} · ${quoteReason.name}` }
}

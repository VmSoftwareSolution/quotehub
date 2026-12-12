import { quoteStatuses, quoteStatusLabels, type QuoteListFilter, type QuoteSortField, type QuoteStatus } from '@/entities/quote'
import type { SortOrder } from '@/shared/api'

export const quotePageSizeOptions = [10, 20, 50] as const

const defaultPageSize = 20

const sortFields: readonly QuoteSortField[] = ['number', 'issue_date', 'client', 'amount', 'status', 'created_at']

const defaultSortBy: QuoteSortField = 'number'

const ascendingByDefault: readonly QuoteSortField[] = ['client', 'status']

function defaultSortOrder(sortBy: QuoteSortField): SortOrder {
  return ascendingByDefault.includes(sortBy) ? 'asc' : 'desc'
}

function readPage(value: string | null): number {
  const page = Number(value)
  return Number.isInteger(page) && page > 0 ? page : 1
}

function readPageSize(value: string | null): number {
  return quotePageSizeOptions.find((option) => String(option) === value) ?? defaultPageSize
}

function readSortBy(value: string | null): QuoteSortField {
  return sortFields.find((field) => field === value) ?? defaultSortBy
}

function readStatus(value: string | null): QuoteStatus | null {
  return quoteStatuses.find((status) => status === value) ?? null
}

const isoDatePattern = /^\d{4}-\d{2}-\d{2}$/

const uuidPattern = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i

function readIsoDate(value: string | null): string {
  return value && isoDatePattern.test(value) ? value : ''
}

function readAmount(value: string | null): number | null {
  if (!value) {
    return null
  }
  const amount = Number(value)
  return Number.isFinite(amount) && amount >= 0 ? amount : null
}

function readQuoteReasonId(value: string | null): string | null {
  return value && uuidPattern.test(value) ? value : null
}

export function readQuoteListFilter(params: URLSearchParams): QuoteListFilter {
  const sortBy = readSortBy(params.get('sort_by'))
  const sortOrder = params.get('sort_order')
  return {
    page: readPage(params.get('page')),
    pageSize: readPageSize(params.get('page_size')),
    search: params.get('search') ?? '',
    status: readStatus(params.get('status')),
    quoteReasonId: readQuoteReasonId(params.get('quote_reason_id')),
    issuedFrom: readIsoDate(params.get('issued_from')),
    issuedTo: readIsoDate(params.get('issued_to')),
    amountMin: readAmount(params.get('amount_min')),
    amountMax: readAmount(params.get('amount_max')),
    sortBy,
    sortOrder: sortOrder === 'asc' || sortOrder === 'desc' ? sortOrder : defaultSortOrder(sortBy),
  }
}

export function toQuoteListParams(filter: QuoteListFilter): URLSearchParams {
  const params = new URLSearchParams()
  if (filter.page > 1) {
    params.set('page', String(filter.page))
  }
  if (filter.pageSize !== defaultPageSize) {
    params.set('page_size', String(filter.pageSize))
  }
  if (filter.search) {
    params.set('search', filter.search)
  }
  if (filter.status !== null) {
    params.set('status', filter.status)
  }
  if (filter.quoteReasonId !== null) {
    params.set('quote_reason_id', filter.quoteReasonId)
  }
  if (filter.issuedFrom) {
    params.set('issued_from', filter.issuedFrom)
  }
  if (filter.issuedTo) {
    params.set('issued_to', filter.issuedTo)
  }
  if (filter.amountMin !== null) {
    params.set('amount_min', String(filter.amountMin))
  }
  if (filter.amountMax !== null) {
    params.set('amount_max', String(filter.amountMax))
  }
  if (filter.sortBy !== defaultSortBy || filter.sortOrder !== defaultSortOrder(filter.sortBy)) {
    params.set('sort_by', filter.sortBy)
    params.set('sort_order', filter.sortOrder)
  }
  return params
}

export function withSortField(filter: QuoteListFilter, value: string): QuoteListFilter {
  const sortBy = readSortBy(value)
  return { ...filter, sortBy, sortOrder: defaultSortOrder(sortBy), page: 1 }
}

export function toggleSort(filter: QuoteListFilter, field: QuoteSortField): QuoteListFilter {
  const sortOrder = filter.sortBy === field ? (filter.sortOrder === 'asc' ? 'desc' : 'asc') : defaultSortOrder(field)
  return { ...filter, sortBy: field, sortOrder, page: 1 }
}

export const sortOptions: readonly { value: QuoteSortField; label: string }[] = [
  { value: 'number', label: 'Número' },
  { value: 'issue_date', label: 'Fecha de emisión' },
  { value: 'client', label: 'Cliente' },
  { value: 'amount', label: 'Valor' },
  { value: 'status', label: 'Estado' },
  { value: 'created_at', label: 'Fecha de creación' },
]

const allStatuses = 'all'

export type StatusOption = QuoteStatus | typeof allStatuses

export const statusOptions: readonly { value: StatusOption; label: string }[] = [
  { value: allStatuses, label: 'Todas' },
  ...quoteStatuses.map((status) => ({ value: status, label: quoteStatusLabels[status] })),
]

export function toStatusOption(status: QuoteStatus | null): StatusOption {
  return status ?? allStatuses
}

export function fromStatusOption(option: StatusOption): QuoteStatus | null {
  return option === allStatuses ? null : option
}

export type AdvancedFilter = Pick<QuoteListFilter, 'quoteReasonId' | 'issuedFrom' | 'issuedTo' | 'amountMin' | 'amountMax'>

export const emptyAdvancedFilter: AdvancedFilter = {
  quoteReasonId: null,
  issuedFrom: '',
  issuedTo: '',
  amountMin: null,
  amountMax: null,
}

export function countAdvancedFilters(filter: QuoteListFilter): number {
  return [filter.quoteReasonId !== null, Boolean(filter.issuedFrom || filter.issuedTo), filter.amountMin !== null || filter.amountMax !== null].filter(Boolean)
    .length
}

export function hasActiveFilters(filter: QuoteListFilter): boolean {
  return Boolean(filter.search || filter.status !== null || countAdvancedFilters(filter) > 0)
}

export function withoutFilters(filter: QuoteListFilter): QuoteListFilter {
  return { ...filter, ...emptyAdvancedFilter, search: '', status: null, page: 1 }
}

import type { QuoteReasonListFilter, QuoteReasonSortField } from '@/entities/quote-reason'
import type { SortOrder } from '@/shared/api'

export const quoteReasonPageSizeOptions = [10, 20, 50] as const

const defaultPageSize = 20

const sortFields: readonly QuoteReasonSortField[] = ['name', 'abbreviation', 'status', 'created_at']

const defaultSortBy: QuoteReasonSortField = 'name'

function defaultSortOrder(sortBy: QuoteReasonSortField): SortOrder {
  return sortBy === 'created_at' ? 'desc' : 'asc'
}

function readPage(value: string | null): number {
  const page = Number(value)
  return Number.isInteger(page) && page > 0 ? page : 1
}

function readPageSize(value: string | null): number {
  return quoteReasonPageSizeOptions.find((option) => String(option) === value) ?? defaultPageSize
}

function readSortBy(value: string | null): QuoteReasonSortField {
  return sortFields.find((field) => field === value) ?? defaultSortBy
}

function readIsActive(value: string | null): boolean | null {
  if (value === 'true') {
    return true
  }
  return value === 'false' ? false : null
}

export function readQuoteReasonListFilter(params: URLSearchParams): QuoteReasonListFilter {
  const sortBy = readSortBy(params.get('sort_by'))
  const sortOrder = params.get('sort_order')
  return {
    page: readPage(params.get('page')),
    pageSize: readPageSize(params.get('page_size')),
    search: params.get('search') ?? '',
    isActive: readIsActive(params.get('is_active')),
    sortBy,
    sortOrder: sortOrder === 'asc' || sortOrder === 'desc' ? sortOrder : defaultSortOrder(sortBy),
  }
}

export function toQuoteReasonListParams(filter: QuoteReasonListFilter): URLSearchParams {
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
  if (filter.isActive !== null) {
    params.set('is_active', String(filter.isActive))
  }
  if (filter.sortBy !== defaultSortBy || filter.sortOrder !== defaultSortOrder(filter.sortBy)) {
    params.set('sort_by', filter.sortBy)
    params.set('sort_order', filter.sortOrder)
  }
  return params
}

export function withSortField(filter: QuoteReasonListFilter, value: string): QuoteReasonListFilter {
  const sortBy = readSortBy(value)
  return { ...filter, sortBy, sortOrder: defaultSortOrder(sortBy), page: 1 }
}

export function toggleSort(filter: QuoteReasonListFilter, field: QuoteReasonSortField): QuoteReasonListFilter {
  const sortOrder = filter.sortBy === field ? (filter.sortOrder === 'asc' ? 'desc' : 'asc') : defaultSortOrder(field)
  return { ...filter, sortBy: field, sortOrder, page: 1 }
}

export const sortOptions: readonly { value: QuoteReasonSortField; label: string }[] = [
  { value: 'name', label: 'Nombre' },
  { value: 'abbreviation', label: 'Abreviación' },
  { value: 'status', label: 'Estado' },
  { value: 'created_at', label: 'Fecha de creación' },
]

export type StatusOption = 'all' | 'active' | 'inactive'

export const statusOptions: readonly { value: StatusOption; label: string }[] = [
  { value: 'all', label: 'Todos' },
  { value: 'active', label: 'Activos' },
  { value: 'inactive', label: 'Inactivos' },
]

export function toStatusOption(isActive: boolean | null): StatusOption {
  if (isActive === null) {
    return 'all'
  }
  return isActive ? 'active' : 'inactive'
}

export function fromStatusOption(option: StatusOption): boolean | null {
  return option === 'all' ? null : option === 'active'
}

export function hasActiveFilters(filter: QuoteReasonListFilter): boolean {
  return Boolean(filter.search || filter.isActive !== null)
}

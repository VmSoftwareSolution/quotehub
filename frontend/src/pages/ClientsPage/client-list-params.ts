import type { ClientListFilter, ClientSortField } from '@/entities/client'
import type { SortOrder } from '@/shared/api'

export const clientPageSizeOptions = [10, 20, 50] as const

const defaultPageSize = 20

const sortFields: readonly ClientSortField[] = ['name', 'city', 'status', 'created_at']

const defaultSortBy: ClientSortField = 'name'

function defaultSortOrder(sortBy: ClientSortField): SortOrder {
  return sortBy === 'created_at' ? 'desc' : 'asc'
}

function readPage(value: string | null): number {
  const page = Number(value)
  return Number.isInteger(page) && page > 0 ? page : 1
}

function readPageSize(value: string | null): number {
  return clientPageSizeOptions.find((option) => String(option) === value) ?? defaultPageSize
}

function readSortBy(value: string | null): ClientSortField {
  return sortFields.find((field) => field === value) ?? defaultSortBy
}

function readIsActive(value: string | null): boolean | null {
  if (value === 'true') {
    return true
  }
  return value === 'false' ? false : null
}

export function readClientListFilter(params: URLSearchParams): ClientListFilter {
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

export function toClientListParams(filter: ClientListFilter): URLSearchParams {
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

export function withSortField(filter: ClientListFilter, value: string): ClientListFilter {
  const sortBy = readSortBy(value)
  return { ...filter, sortBy, sortOrder: defaultSortOrder(sortBy), page: 1 }
}

export function toggleSort(filter: ClientListFilter, field: ClientSortField): ClientListFilter {
  const sortOrder = filter.sortBy === field ? (filter.sortOrder === 'asc' ? 'desc' : 'asc') : defaultSortOrder(field)
  return { ...filter, sortBy: field, sortOrder, page: 1 }
}

export const sortOptions: readonly { value: ClientSortField; label: string }[] = [
  { value: 'name', label: 'Nombre' },
  { value: 'city', label: 'Ciudad' },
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

export function hasActiveFilters(filter: ClientListFilter): boolean {
  return Boolean(filter.search || filter.isActive !== null)
}

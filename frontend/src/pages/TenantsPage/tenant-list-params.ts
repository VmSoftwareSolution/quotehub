import type { TenantListFilter, TenantSortField } from '@/entities/tenant'
import type { SortOrder } from '@/shared/api'

export const tenantPageSizeOptions = [10, 20, 50] as const

const defaultPageSize = 20

const sortFields: readonly TenantSortField[] = ['name', 'document_number', 'status', 'created_at']

const defaultSortBy: TenantSortField = 'created_at'

function defaultSortOrder(sortBy: TenantSortField): SortOrder {
  return sortBy === 'created_at' ? 'desc' : 'asc'
}

function readPage(value: string | null): number {
  const page = Number(value)
  return Number.isInteger(page) && page > 0 ? page : 1
}

function readPageSize(value: string | null): number {
  return tenantPageSizeOptions.find((option) => String(option) === value) ?? defaultPageSize
}

function readSortBy(value: string | null): TenantSortField {
  return sortFields.find((field) => field === value) ?? defaultSortBy
}

function readIsActive(value: string | null): boolean | null {
  if (value === 'true') {
    return true
  }
  return value === 'false' ? false : null
}

export function readTenantListFilter(params: URLSearchParams): TenantListFilter {
  const sortBy = readSortBy(params.get('sort_by'))
  const sortOrder = params.get('sort_order')
  return {
    page: readPage(params.get('page')),
    pageSize: readPageSize(params.get('page_size')),
    name: params.get('name') ?? '',
    documentNumber: params.get('document_number') ?? '',
    isActive: readIsActive(params.get('is_active')),
    sortBy,
    sortOrder: sortOrder === 'asc' || sortOrder === 'desc' ? sortOrder : defaultSortOrder(sortBy),
  }
}

export function toTenantListParams(filter: TenantListFilter): URLSearchParams {
  const params = new URLSearchParams()
  if (filter.page > 1) {
    params.set('page', String(filter.page))
  }
  if (filter.pageSize !== defaultPageSize) {
    params.set('page_size', String(filter.pageSize))
  }
  if (filter.name) {
    params.set('name', filter.name)
  }
  if (filter.documentNumber) {
    params.set('document_number', filter.documentNumber)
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

export function withSortField(filter: TenantListFilter, value: string): TenantListFilter {
  const sortBy = readSortBy(value)
  return { ...filter, sortBy, sortOrder: defaultSortOrder(sortBy), page: 1 }
}

export function toggleSort(filter: TenantListFilter, field: TenantSortField): TenantListFilter {
  const sortOrder = filter.sortBy === field ? (filter.sortOrder === 'asc' ? 'desc' : 'asc') : defaultSortOrder(field)
  return { ...filter, sortBy: field, sortOrder, page: 1 }
}

export const sortOptions: readonly { value: TenantSortField; label: string }[] = [
  { value: 'created_at', label: 'Fecha de creación' },
  { value: 'name', label: 'Nombre' },
  { value: 'document_number', label: 'Identificación' },
  { value: 'status', label: 'Estado' },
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

export function hasActiveFilters(filter: TenantListFilter): boolean {
  return Boolean(filter.name || filter.documentNumber || filter.isActive !== null)
}

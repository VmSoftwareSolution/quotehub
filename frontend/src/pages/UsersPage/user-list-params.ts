import { userRoleLabels, userRoles, type UserListFilter, type UserRole, type UserSortField } from '@/entities/user'
import type { SortOrder } from '@/shared/api'

export const userPageSizeOptions = [10, 20, 50] as const

const defaultPageSize = 20

const sortFields: readonly UserSortField[] = ['name', 'email', 'role', 'status', 'created_at']

const defaultSortBy: UserSortField = 'created_at'

function defaultSortOrder(sortBy: UserSortField): SortOrder {
  return sortBy === 'created_at' ? 'desc' : 'asc'
}

function readPage(value: string | null): number {
  const page = Number(value)
  return Number.isInteger(page) && page > 0 ? page : 1
}

function readPageSize(value: string | null): number {
  return userPageSizeOptions.find((option) => String(option) === value) ?? defaultPageSize
}

function readSortBy(value: string | null): UserSortField {
  return sortFields.find((field) => field === value) ?? defaultSortBy
}

function readRole(value: string | null): UserRole | null {
  return userRoles.find((role) => role === value) ?? null
}

function readIsActive(value: string | null): boolean | null {
  if (value === 'true') {
    return true
  }
  return value === 'false' ? false : null
}

export function readUserListFilter(params: URLSearchParams): UserListFilter {
  const sortBy = readSortBy(params.get('sort_by'))
  const sortOrder = params.get('sort_order')
  return {
    page: readPage(params.get('page')),
    pageSize: readPageSize(params.get('page_size')),
    search: params.get('search') ?? '',
    role: readRole(params.get('role')),
    isActive: readIsActive(params.get('is_active')),
    sortBy,
    sortOrder: sortOrder === 'asc' || sortOrder === 'desc' ? sortOrder : defaultSortOrder(sortBy),
  }
}

export function toUserListParams(filter: UserListFilter): URLSearchParams {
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
  if (filter.role) {
    params.set('role', filter.role)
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

export function withSortField(filter: UserListFilter, value: string): UserListFilter {
  const sortBy = readSortBy(value)
  return { ...filter, sortBy, sortOrder: defaultSortOrder(sortBy), page: 1 }
}

export function toggleSort(filter: UserListFilter, field: UserSortField): UserListFilter {
  const sortOrder = filter.sortBy === field ? (filter.sortOrder === 'asc' ? 'desc' : 'asc') : defaultSortOrder(field)
  return { ...filter, sortBy: field, sortOrder, page: 1 }
}

export function withRole(filter: UserListFilter, value: string): UserListFilter {
  return { ...filter, role: readRole(value), page: 1 }
}

export const sortOptions: readonly { value: UserSortField; label: string }[] = [
  { value: 'created_at', label: 'Fecha de creación' },
  { value: 'name', label: 'Nombre' },
  { value: 'email', label: 'Correo' },
  { value: 'role', label: 'Rol' },
  { value: 'status', label: 'Estado' },
]

export const roleOptions: readonly { value: UserRole | ''; label: string }[] = [
  { value: '', label: 'Todos los roles' },
  ...userRoles.map((role) => ({ value: role, label: userRoleLabels[role] })),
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

export function hasActiveFilters(filter: UserListFilter): boolean {
  return Boolean(filter.search || filter.role || filter.isActive !== null)
}

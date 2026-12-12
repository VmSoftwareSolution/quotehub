import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { ApiError, apiRequest, type PagedResult, type Sort } from '@/shared/api'
import type { TenantUser, TenantUserDetail, UserRole, UserSortField } from '../model/types'

export interface UserListFilter extends Sort<UserSortField> {
  page: number
  pageSize: number
  search: string
  role: UserRole | null
  isActive: boolean | null
}

export const userQueryKeys = {
  all: (tenantId: string) => ['tenants', tenantId, 'users'] as const,
  list: (tenantId: string, filter: UserListFilter) => [...userQueryKeys.all(tenantId), 'list', filter] as const,
  detail: (tenantId: string, userId: string) => [...userQueryKeys.all(tenantId), 'detail', userId] as const,
}

export function tenantUsersPath(tenantId: string, userId?: string): string {
  const base = `/api/tenants/${encodeURIComponent(tenantId)}/users`
  return userId ? `${base}/${encodeURIComponent(userId)}` : base
}

function toQueryString(filter: UserListFilter): string {
  const params = new URLSearchParams({
    page: String(filter.page),
    page_size: String(filter.pageSize),
    sort_by: filter.sortBy,
    sort_order: filter.sortOrder,
  })
  if (filter.search) {
    params.set('search', filter.search)
  }
  if (filter.role) {
    params.set('role', filter.role)
  }
  if (filter.isActive !== null) {
    params.set('is_active', String(filter.isActive))
  }
  return params.toString()
}

export function useTenantUsers(tenantId: string, filter: UserListFilter) {
  return useQuery({
    queryKey: userQueryKeys.list(tenantId, filter),
    queryFn: ({ signal }) =>
      apiRequest<PagedResult<TenantUser>>(`${tenantUsersPath(tenantId)}?${toQueryString(filter)}`, { method: 'GET', signal }),
    placeholderData: keepPreviousData,
  })
}

export function useTenantUser(tenantId: string, userId: string) {
  return useQuery({
    queryKey: userQueryKeys.detail(tenantId, userId),
    queryFn: ({ signal }) => apiRequest<TenantUserDetail>(tenantUsersPath(tenantId, userId), { method: 'GET', signal }),
    select: (response) => response.results,
    retry: (failureCount, error) => !(error instanceof ApiError && error.status === 404) && failureCount < 3,
  })
}

import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { ApiError, apiRequest, type PagedResult, type Sort } from '@/shared/api'
import type { TenantDetail, TenantSortField, TenantSummary } from '../model/types'

export interface TenantListFilter extends Sort<TenantSortField> {
  page: number
  pageSize: number
  name: string
  documentNumber: string
  isActive: boolean | null
}

export const tenantQueryKeys = {
  all: ['tenants'] as const,
  list: (filter: TenantListFilter) => [...tenantQueryKeys.all, 'list', filter] as const,
  detail: (tenantId: string) => [...tenantQueryKeys.all, 'detail', tenantId] as const,
}

function toQueryString(filter: TenantListFilter): string {
  const params = new URLSearchParams({
    page: String(filter.page),
    page_size: String(filter.pageSize),
    sort_by: filter.sortBy,
    sort_order: filter.sortOrder,
  })
  if (filter.name) {
    params.set('name', filter.name)
  }
  if (filter.documentNumber) {
    params.set('document_number', filter.documentNumber)
  }
  if (filter.isActive !== null) {
    params.set('is_active', String(filter.isActive))
  }
  return params.toString()
}

export function useTenants(filter: TenantListFilter) {
  return useQuery({
    queryKey: tenantQueryKeys.list(filter),
    queryFn: ({ signal }) =>
      apiRequest<PagedResult<TenantSummary>>(`/api/admin/tenants?${toQueryString(filter)}`, { method: 'GET', signal }),
    placeholderData: keepPreviousData,
  })
}

export function useTenant(tenantId: string) {
  return useQuery({
    queryKey: tenantQueryKeys.detail(tenantId),
    queryFn: ({ signal }) => apiRequest<TenantDetail>(`/api/admin/tenants/${encodeURIComponent(tenantId)}`, { method: 'GET', signal }),
    select: (response) => response.results,
    retry: (failureCount, error) => !(error instanceof ApiError && error.status === 404) && failureCount < 3,
  })
}

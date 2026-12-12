import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { ApiError, apiRequest, type PagedResult, type Sort } from '@/shared/api'
import type { Client, ClientDetail, ClientSortField } from '../model/types'

export interface ClientListFilter extends Sort<ClientSortField> {
  page: number
  pageSize: number
  search: string
  isActive: boolean | null
}

export const activeClientsFilter: ClientListFilter = {
  page: 1,
  pageSize: 100,
  search: '',
  isActive: true,
  sortBy: 'name',
  sortOrder: 'asc',
}

export const clientQueryKeys = {
  all: (tenantId: string) => ['tenants', tenantId, 'clients'] as const,
  list: (tenantId: string, filter: ClientListFilter) => [...clientQueryKeys.all(tenantId), 'list', filter] as const,
  detail: (tenantId: string, clientId: string) => [...clientQueryKeys.all(tenantId), 'detail', clientId] as const,
}

export function tenantClientsPath(tenantId: string, clientId?: string): string {
  const base = `/api/tenants/${encodeURIComponent(tenantId)}/clients`
  return clientId ? `${base}/${encodeURIComponent(clientId)}` : base
}

function toQueryString(filter: ClientListFilter): string {
  const params = new URLSearchParams({
    page: String(filter.page),
    page_size: String(filter.pageSize),
    sort_by: filter.sortBy,
    sort_order: filter.sortOrder,
  })
  if (filter.search) {
    params.set('search', filter.search)
  }
  if (filter.isActive !== null) {
    params.set('is_active', String(filter.isActive))
  }
  return params.toString()
}

export function useClients(tenantId: string, filter: ClientListFilter) {
  return useQuery({
    queryKey: clientQueryKeys.list(tenantId, filter),
    queryFn: ({ signal }) => apiRequest<PagedResult<Client>>(`${tenantClientsPath(tenantId)}?${toQueryString(filter)}`, { method: 'GET', signal }),
    placeholderData: keepPreviousData,
  })
}

export function useClient(tenantId: string, clientId: string) {
  return useQuery({
    queryKey: clientQueryKeys.detail(tenantId, clientId),
    queryFn: ({ signal }) => apiRequest<ClientDetail>(tenantClientsPath(tenantId, clientId), { method: 'GET', signal }),
    select: (response) => response.results,
    retry: (failureCount, error) => !(error instanceof ApiError && error.status === 404) && failureCount < 3,
  })
}

import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { ApiError, apiRequest, type PagedResult, type Sort } from '@/shared/api'
import type { QuoteReason, QuoteReasonDetail, QuoteReasonSortField } from '../model/types'

export interface QuoteReasonListFilter extends Sort<QuoteReasonSortField> {
  page: number
  pageSize: number
  search: string
  isActive: boolean | null
}

export const quoteReasonQueryKeys = {
  all: (tenantId: string) => ['tenants', tenantId, 'quote-reasons'] as const,
  list: (tenantId: string, filter: QuoteReasonListFilter) => [...quoteReasonQueryKeys.all(tenantId), 'list', filter] as const,
  detail: (tenantId: string, quoteReasonId: string) => [...quoteReasonQueryKeys.all(tenantId), 'detail', quoteReasonId] as const,
}

export function tenantQuoteReasonsPath(tenantId: string, quoteReasonId?: string): string {
  const base = `/api/tenants/${encodeURIComponent(tenantId)}/quote-reasons`
  return quoteReasonId ? `${base}/${encodeURIComponent(quoteReasonId)}` : base
}

function toQueryString(filter: QuoteReasonListFilter): string {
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

export function useQuoteReasons(tenantId: string, filter: QuoteReasonListFilter) {
  return useQuery({
    queryKey: quoteReasonQueryKeys.list(tenantId, filter),
    queryFn: ({ signal }) =>
      apiRequest<PagedResult<QuoteReason>>(`${tenantQuoteReasonsPath(tenantId)}?${toQueryString(filter)}`, { method: 'GET', signal }),
    placeholderData: keepPreviousData,
  })
}

export function useQuoteReason(tenantId: string, quoteReasonId: string) {
  return useQuery({
    queryKey: quoteReasonQueryKeys.detail(tenantId, quoteReasonId),
    queryFn: ({ signal }) => apiRequest<QuoteReasonDetail>(tenantQuoteReasonsPath(tenantId, quoteReasonId), { method: 'GET', signal }),
    select: (response) => response.results,
    retry: (failureCount, error) => !(error instanceof ApiError && error.status === 404) && failureCount < 3,
  })
}

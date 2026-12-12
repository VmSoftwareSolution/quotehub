import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { ApiError, apiRequest, type PagedResult, type Sort } from '@/shared/api'
import type { Quote, QuoteDetail, QuotePreview, QuoteSortField, QuoteStatus } from '../model/types'

export interface QuoteListFilter extends Sort<QuoteSortField> {
  page: number
  pageSize: number
  search: string
  status: QuoteStatus | null
  quoteReasonId: string | null
  issuedFrom: string
  issuedTo: string
  amountMin: number | null
  amountMax: number | null
}

export const quoteQueryKeys = {
  all: (tenantId: string) => ['tenants', tenantId, 'quotes'] as const,
  list: (tenantId: string, filter: QuoteListFilter) => [...quoteQueryKeys.all(tenantId), 'list', filter] as const,
  detail: (tenantId: string, quoteId: string) => [...quoteQueryKeys.all(tenantId), 'detail', quoteId] as const,
  preview: (tenantId: string, quoteId: string, version: number) => [...quoteQueryKeys.all(tenantId), 'preview', quoteId, version] as const,
}

export function tenantQuotesPath(tenantId: string, quoteId?: string): string {
  const base = `/api/tenants/${encodeURIComponent(tenantId)}/quotes`
  return quoteId ? `${base}/${encodeURIComponent(quoteId)}` : base
}

function toQueryString(filter: QuoteListFilter): string {
  const params = new URLSearchParams({
    page: String(filter.page),
    page_size: String(filter.pageSize),
    sort_by: filter.sortBy,
    sort_order: filter.sortOrder,
  })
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
  return params.toString()
}

export function useQuotes(tenantId: string, filter: QuoteListFilter) {
  return useQuery({
    queryKey: quoteQueryKeys.list(tenantId, filter),
    queryFn: ({ signal }) => apiRequest<PagedResult<Quote>>(`${tenantQuotesPath(tenantId)}?${toQueryString(filter)}`, { method: 'GET', signal }),
    placeholderData: keepPreviousData,
  })
}

export function useQuote(tenantId: string, quoteId: string) {
  return useQuery({
    queryKey: quoteQueryKeys.detail(tenantId, quoteId),
    queryFn: ({ signal }) => apiRequest<QuoteDetail>(tenantQuotesPath(tenantId, quoteId), { method: 'GET', signal }),
    select: (response) => response.results,
    retry: (failureCount, error) => !(error instanceof ApiError && error.status === 404) && failureCount < 3,
  })
}

export function useQuotePreview(tenantId: string, quoteId: string, version: number, enabled: boolean) {
  return useQuery({
    queryKey: quoteQueryKeys.preview(tenantId, quoteId, version),
    queryFn: ({ signal }) => apiRequest<QuotePreview>(`${tenantQuotesPath(tenantId, quoteId)}/preview`, { method: 'GET', signal }),
    select: (response) => response.results,
    enabled,
    staleTime: Infinity,
    retry: (failureCount, error) => !(error instanceof ApiError && error.status < 500) && failureCount < 1,
  })
}

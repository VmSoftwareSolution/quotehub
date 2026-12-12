import { useEffect, useId, useState } from 'react'
import { Link, useParams, useSearchParams } from 'react-router'
import { QuoteCardList, QuotesListSkeleton, QuotesTable, useQuotes, type Quote, type QuoteListFilter } from '@/entities/quote'
import { activeQuoteReasonsFilter, toQuoteReasonOption, useQuoteReasons, type QuoteReasonListFilter } from '@/entities/quote-reason'
import { useMyWorkspace } from '@/entities/workspace'
import { describeApiError } from '@/shared/api'
import { cn } from '@/shared/lib/cn'
import { useDebouncedValue } from '@/shared/lib/use-debounced-value'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Button } from '@/shared/ui/Button'
import { ChipGroup } from '@/shared/ui/ChipGroup'
import { CompactSelect } from '@/shared/ui/CompactSelect'
import { EmptyState } from '@/shared/ui/EmptyState'
import { PageHeader } from '@/shared/ui/PageHeader'
import { Pagination } from '@/shared/ui/Pagination'
import { SearchInput } from '@/shared/ui/SearchInput'
import { ActiveFilterChips } from './ActiveFilterChips'
import { describeActiveFilters } from './active-filters'
import { QuoteFiltersPanel } from './QuoteFiltersPanel'
import {
  countAdvancedFilters,
  fromStatusOption,
  hasActiveFilters,
  quotePageSizeOptions,
  readQuoteListFilter,
  sortOptions,
  statusOptions,
  toggleSort,
  toQuoteListParams,
  toStatusOption,
  withoutFilters,
  withSortField,
  type AdvancedFilter,
} from './quote-list-params'

const typingDelayMs = 250

const allQuoteReasonsFilter: QuoteReasonListFilter = { ...activeQuoteReasonsFilter, isActive: null }

const createLinkClassName =
  'inline-flex h-10 items-center gap-2 rounded-lg bg-indigo-600 px-4 text-sm font-medium text-white shadow-sm transition-colors hover:bg-indigo-500 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600'

export function QuotesPage() {
  const { tenantId = '' } = useParams()
  const workspace = useMyWorkspace(tenantId)
  const [searchParams, setSearchParams] = useSearchParams()
  const filter = readQuoteListFilter(searchParams)
  const [searchInput, setSearchInput] = useState(filter.search)
  const debouncedSearch = useDebouncedValue(searchInput.trim(), typingDelayMs)
  const quotes = useQuotes(tenantId, filter)
  const quoteReasons = useQuoteReasons(tenantId, allQuoteReasonsFilter)
  const advancedFilterCount = countAdvancedFilters(filter)
  const [isPanelOpen, setIsPanelOpen] = useState(advancedFilterCount > 0)
  const filtersPanelId = useId()
  const isTypingSettled = debouncedSearch === searchInput.trim()
  useDocumentTitle(workspace.data ? `Cuentas de cobro · ${workspace.data.display_name}` : 'Cuentas de cobro')

  useEffect(() => {
    const current = readQuoteListFilter(searchParams)
    if (isTypingSettled && debouncedSearch !== current.search) {
      setSearchParams(toQuoteListParams({ ...current, search: debouncedSearch, page: 1 }), { replace: true })
    }
  }, [isTypingSettled, debouncedSearch, searchParams, setSearchParams])

  function applyFilter(next: QuoteListFilter, replace = false) {
    setSearchParams(toQuoteListParams(next), { replace })
  }

  function applyAdvanced(next: Partial<AdvancedFilter>) {
    applyFilter({ ...filter, ...next, page: 1 })
  }

  function clearFilters() {
    setSearchInput('')
    applyFilter(withoutFilters(filter))
  }

  const quoteReasonOptions = quoteReasons.data?.results.items.map(toQuoteReasonOption) ?? []
  const activeFilterChips = describeActiveFilters(filter, (id) => quoteReasonOptions.find((option) => option.id === id)?.label).map((active) => ({
    id: active.id,
    label: active.label,
    onRemove: () => {
      if (active.id === 'search') {
        setSearchInput('')
      }
      applyFilter({ ...filter, ...active.reset, page: 1 })
    },
  }))

  const basePath = `/workspaces/${tenantId}`
  const newQuotePath = `${basePath}/quotes/new`
  const detailPath = (quote: Quote) => `${basePath}/quotes/${quote.id}`
  const result = quotes.data?.results
  const isFiltered = hasActiveFilters(filter)
  const isRefreshing = quotes.isPlaceholderData && quotes.isFetching

  return (
    <div>
      <PageHeader
        title="Cuentas de cobro"
        description={
          <span aria-live="polite">
            {result
              ? `${result.total_count} ${result.total_count === 1 ? 'cuenta de cobro' : 'cuentas de cobro'}${isFiltered ? ' con los filtros aplicados' : ' en este espacio de trabajo'}.`
              : 'Emite, descarga y da seguimiento al pago de tus cuentas de cobro.'}
          </span>
        }
        actions={
          <Link to={newQuotePath} className={createLinkClassName}>
            {plusIcon}
            Nueva cuenta de cobro
          </Link>
        }
      />

      <section aria-label="Listado de cuentas de cobro" className="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
        <div className="space-y-3 border-b border-slate-200 bg-white p-4">
          <div className="flex gap-2">
            <div className="min-w-0 flex-1">
              <SearchInput
                aria-label="Buscar cuentas de cobro"
                aria-describedby={`${filtersPanelId}-hint`}
                placeholder="Buscar por cliente, concepto, número, valor o fecha"
                value={searchInput}
                onValueChange={setSearchInput}
                clearLabel="Borrar búsqueda"
                maxLength={500}
              />
            </div>
            <button
              type="button"
              aria-expanded={isPanelOpen}
              aria-controls={filtersPanelId}
              onClick={() => setIsPanelOpen((open) => !open)}
              className={cn(
                'inline-flex h-[38px] shrink-0 items-center gap-2 rounded-lg border px-3 text-sm font-medium shadow-xs transition-colors focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600',
                isPanelOpen || advancedFilterCount > 0
                  ? 'border-indigo-300 bg-indigo-50 text-indigo-700 hover:bg-indigo-100'
                  : 'border-slate-300 bg-white text-slate-700 hover:bg-slate-50',
              )}
            >
              {filterIcon}
              <span className="hidden sm:inline">Filtros</span>
              {advancedFilterCount > 0 && (
                <span className="grid size-5 place-items-center rounded-full bg-indigo-600 text-xs font-semibold text-white" aria-label={`${advancedFilterCount} activos`}>
                  {advancedFilterCount}
                </span>
              )}
            </button>
          </div>
          <p id={`${filtersPanelId}-hint`} className="-mt-1 text-xs text-slate-500">
            Ejemplos: <span className="font-medium text-slate-600">Constructora</span>, <span className="font-medium text-slate-600">#12</span>,{' '}
            <span className="font-medium text-slate-600">1.500.000</span> o <span className="font-medium text-slate-600">15/12/2026</span>.
          </p>

          <ChipGroup
            label="Estado"
            value={toStatusOption(filter.status)}
            options={statusOptions}
            onChange={(option) => applyFilter({ ...filter, status: fromStatusOption(option), page: 1 })}
          />

          {isPanelOpen && <QuoteFiltersPanel id={filtersPanelId} filter={filter} quoteReasons={quoteReasonOptions} onChange={applyAdvanced} />}

          <div className="flex flex-wrap items-center justify-between gap-2 text-sm">
            <ActiveFilterChips chips={activeFilterChips} onClearAll={clearFilters} />
            <div className="ml-auto flex items-center gap-2 md:hidden">
              <label htmlFor="quote-sort" className="text-slate-500">
                Ordenar por
              </label>
              <CompactSelect id="quote-sort" value={filter.sortBy} onChange={(event) => applyFilter(withSortField(filter, event.target.value))}>
                {sortOptions.map((option) => (
                  <option key={option.value} value={option.value}>
                    {option.label}
                  </option>
                ))}
              </CompactSelect>
              <button
                type="button"
                className="inline-flex h-9 items-center rounded-lg border border-slate-300 bg-white px-3 text-sm font-medium text-slate-700 shadow-xs transition-colors hover:bg-slate-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600"
                aria-label={filter.sortOrder === 'asc' ? 'Orden ascendente, cambiar a descendente' : 'Orden descendente, cambiar a ascendente'}
                onClick={() => applyFilter(toggleSort(filter, filter.sortBy))}
              >
                {filter.sortOrder === 'asc' ? '↑' : '↓'}
              </button>
            </div>
          </div>
        </div>

        <div className="relative">
          {isRefreshing && (
            <div className="absolute inset-x-0 top-0 h-0.5 overflow-hidden bg-indigo-100" aria-hidden="true">
              <div className="h-full w-1/3 animate-pulse bg-indigo-500" />
            </div>
          )}

          {quotes.isPending && <QuotesListSkeleton rows={6} />}

          {quotes.isError && (
            <EmptyState
              icon={warningIcon}
              title="No se pudieron cargar las cuentas de cobro"
              description={describeApiError(quotes.error)}
              action={
                <Button variant="secondary" onClick={() => void quotes.refetch()} isLoading={quotes.isFetching}>
                  Reintentar
                </Button>
              }
            />
          )}

          {result && result.items.length === 0 && (
            <EmptyState
              icon={isFiltered ? searchIcon : documentIcon}
              title={isFiltered ? 'Sin resultados' : 'Aún no hay cuentas de cobro'}
              description={
                isFiltered
                  ? 'Ninguna cuenta de cobro coincide con la búsqueda. Prueba con otro texto, amplía el rango de fechas o de valor, o quita algún filtro.'
                  : 'Crea tu primera cuenta de cobro: elige el cliente, el motivo y el valor, y descárgala en PDF cuando esté lista.'
              }
              action={
                isFiltered ? (
                  <Button variant="secondary" onClick={clearFilters}>
                    Limpiar filtros
                  </Button>
                ) : (
                  <Link to={newQuotePath} className={createLinkClassName}>
                    {plusIcon}
                    Crear cuenta de cobro
                  </Link>
                )
              }
            />
          )}

          {result && result.items.length > 0 && (
            <div className={cn('transition-opacity', isRefreshing && 'opacity-60')} aria-busy={isRefreshing}>
              <div className="hidden md:block">
                <QuotesTable quotes={result.items} sort={filter} onSort={(field) => applyFilter(toggleSort(filter, field))} detailPath={detailPath} />
              </div>
              <div className="md:hidden">
                <QuoteCardList quotes={result.items} detailPath={detailPath} />
              </div>
            </div>
          )}
        </div>

        {result && result.total_count > 0 && (
          <div className="border-t border-slate-200 bg-slate-50/60 px-4 py-3 sm:px-6">
            <Pagination
              page={result.page}
              totalPages={result.total_pages}
              totalCount={result.total_count}
              pageSize={filter.pageSize}
              pageSizeOptions={quotePageSizeOptions}
              onPageChange={(page) => applyFilter({ ...filter, page })}
              onPageSizeChange={(pageSize) => applyFilter({ ...filter, pageSize, page: 1 })}
            />
          </div>
        )}
      </section>
    </div>
  )
}

const plusIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-4">
    <path d="M10.75 4.75a.75.75 0 0 0-1.5 0v4.5h-4.5a.75.75 0 0 0 0 1.5h4.5v4.5a.75.75 0 0 0 1.5 0v-4.5h4.5a.75.75 0 0 0 0-1.5h-4.5v-4.5Z" />
  </svg>
)

const filterIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-4">
    <path d="M10 3.75a2 2 0 1 0-4 0 2 2 0 0 0 4 0ZM17.25 4.5a.75.75 0 0 0 0-1.5h-5.5a.75.75 0 0 0 0 1.5h5.5ZM5 3.75a.75.75 0 0 1-.75.75h-1.5a.75.75 0 0 1 0-1.5h1.5a.75.75 0 0 1 .75.75ZM4.25 17a.75.75 0 0 0 0-1.5h-1.5a.75.75 0 0 0 0 1.5h1.5ZM17.25 17a.75.75 0 0 0 0-1.5h-5.5a.75.75 0 0 0 0 1.5h5.5ZM9 10a.75.75 0 0 1-.75.75h-5.5a.75.75 0 0 1 0-1.5h5.5A.75.75 0 0 1 9 10ZM17.25 10.75a.75.75 0 0 0 0-1.5h-1.5a.75.75 0 0 0 0 1.5h1.5ZM14 10a2 2 0 1 0-4 0 2 2 0 0 0 4 0ZM10 16.25a2 2 0 1 0-4 0 2 2 0 0 0 4 0Z" />
  </svg>
)

const searchIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6">
    <path fillRule="evenodd" d="M9 3.5a5.5 5.5 0 1 0 3.4 9.83l3.13 3.14a.75.75 0 1 0 1.06-1.06l-3.13-3.14A5.5 5.5 0 0 0 9 3.5ZM5 9a4 4 0 1 1 8 0 4 4 0 0 1-8 0Z" clipRule="evenodd" />
  </svg>
)

const documentIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6">
    <path fillRule="evenodd" d="M4.5 2A1.5 1.5 0 0 0 3 3.5v13A1.5 1.5 0 0 0 4.5 18h11a1.5 1.5 0 0 0 1.5-1.5V7.621a1.5 1.5 0 0 0-.44-1.06l-4.12-4.122A1.5 1.5 0 0 0 11.378 2H4.5Zm2.25 8.5a.75.75 0 0 0 0 1.5h6.5a.75.75 0 0 0 0-1.5h-6.5Zm0 3a.75.75 0 0 0 0 1.5h6.5a.75.75 0 0 0 0-1.5h-6.5Z" clipRule="evenodd" />
  </svg>
)

const warningIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6 text-red-500">
    <path fillRule="evenodd" d="M8.49 2.87c.66-1.16 2.36-1.16 3.02 0l6.28 11.04c.66 1.16-.18 2.59-1.51 2.59H3.72c-1.33 0-2.17-1.43-1.51-2.59L8.49 2.87ZM10 6a.75.75 0 0 1 .75.75v3.5a.75.75 0 0 1-1.5 0v-3.5A.75.75 0 0 1 10 6Zm0 9a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z" clipRule="evenodd" />
  </svg>
)

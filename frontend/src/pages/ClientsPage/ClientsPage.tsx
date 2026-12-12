import { useEffect, useState } from 'react'
import { Link, useParams, useSearchParams } from 'react-router'
import {
  ClientCardList,
  ClientsListSkeleton,
  ClientsTable,
  useClients,
  type Client,
  type ClientListFilter,
} from '@/entities/client'
import { useMyWorkspace } from '@/entities/workspace'
import { describeApiError } from '@/shared/api'
import { cn } from '@/shared/lib/cn'
import { useDebouncedValue } from '@/shared/lib/use-debounced-value'
import { useDocumentTitle } from '@/shared/lib/use-document-title'
import { Button } from '@/shared/ui/Button'
import { CompactSelect } from '@/shared/ui/CompactSelect'
import { EmptyState } from '@/shared/ui/EmptyState'
import { PageHeader } from '@/shared/ui/PageHeader'
import { Pagination } from '@/shared/ui/Pagination'
import { SearchInput } from '@/shared/ui/SearchInput'
import { SegmentedControl } from '@/shared/ui/SegmentedControl'
import {
  fromStatusOption,
  hasActiveFilters,
  clientPageSizeOptions,
  readClientListFilter,
  sortOptions,
  statusOptions,
  toggleSort,
  toClientListParams,
  toStatusOption,
  withSortField,
} from './client-list-params'
import { ClientRowActions } from './ClientRowActions'

const typingDelayMs = 250

const createLinkClassName =
  'inline-flex h-10 items-center gap-2 rounded-lg bg-indigo-600 px-4 text-sm font-medium text-white shadow-sm transition-colors hover:bg-indigo-500 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600'

export function ClientsPage() {
  const { tenantId = '' } = useParams()
  const workspace = useMyWorkspace(tenantId)
  const [searchParams, setSearchParams] = useSearchParams()
  const filter = readClientListFilter(searchParams)
  const [searchInput, setSearchInput] = useState(filter.search)
  const debouncedSearch = useDebouncedValue(searchInput.trim(), typingDelayMs)
  const clients = useClients(tenantId, filter)
  const isTypingSettled = debouncedSearch === searchInput.trim()
  useDocumentTitle(workspace.data ? `Clientes · ${workspace.data.display_name}` : 'Clientes')

  useEffect(() => {
    const current = readClientListFilter(searchParams)
    if (isTypingSettled && debouncedSearch !== current.search) {
      setSearchParams(toClientListParams({ ...current, search: debouncedSearch, page: 1 }), { replace: true })
    }
  }, [isTypingSettled, debouncedSearch, searchParams, setSearchParams])

  function applyFilter(next: ClientListFilter, replace = false) {
    setSearchParams(toClientListParams(next), { replace })
  }

  function clearFilters() {
    setSearchInput('')
    applyFilter({ ...filter, search: '', isActive: null, page: 1 })
  }

  const renderActions = (client: Client) => <ClientRowActions tenantId={tenantId} client={client} />

  const newClientPath = `/workspaces/${tenantId}/clients/new`
  const result = clients.data?.results
  const isFiltered = hasActiveFilters(filter)
  const isRefreshing = clients.isPlaceholderData && clients.isFetching

  return (
    <div>
      <PageHeader
        title="Clientes"
        description={
          <span aria-live="polite">
            {result
              ? `${result.total_count} ${result.total_count === 1 ? 'cliente' : 'clientes'}${isFiltered ? ' con los filtros aplicados' : ' en este espacio de trabajo'}.`
              : 'Personas y empresas a las que les emites cuentas de cobro.'}
          </span>
        }
        actions={
          <Link to={newClientPath} className={createLinkClassName}>
            {plusIcon}
            Nuevo cliente
          </Link>
        }
      />

      <section aria-label="Listado de clientes" className="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
        <div className="space-y-3 border-b border-slate-200 bg-white p-4">
          <div className="flex flex-col gap-3 lg:flex-row lg:items-center">
            <SearchInput
              aria-label="Buscar clientes"
              placeholder="Buscar por nombre, ciudad, contacto o número de documento"
              value={searchInput}
              onValueChange={setSearchInput}
              clearLabel="Borrar búsqueda"
              maxLength={500}
              className="flex-1"
            />
            <SegmentedControl
              label="Estado"
              value={toStatusOption(filter.isActive)}
              options={statusOptions}
              onChange={(option) => applyFilter({ ...filter, isActive: fromStatusOption(option), page: 1 })}
            />
          </div>

          <div className="flex flex-wrap items-center justify-between gap-2 text-sm">
            <div className="flex items-center gap-2 md:hidden">
              <label htmlFor="client-sort" className="text-slate-500">
                Ordenar por
              </label>
              <CompactSelect
                id="client-sort"
                value={filter.sortBy}
                onChange={(event) => applyFilter(withSortField(filter, event.target.value))}
              >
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
                {filter.sortOrder === 'asc' ? '↑ Ascendente' : '↓ Descendente'}
              </button>
            </div>
            {isFiltered && (
              <Button variant="ghost" size="sm" onClick={clearFilters} className="ml-auto">
                Limpiar filtros
              </Button>
            )}
          </div>
        </div>

        <div className="relative">
          {isRefreshing && (
            <div className="absolute inset-x-0 top-0 h-0.5 overflow-hidden bg-indigo-100" aria-hidden="true">
              <div className="h-full w-1/3 animate-pulse bg-indigo-500" />
            </div>
          )}

          {clients.isPending && <ClientsListSkeleton rows={6} />}

          {clients.isError && (
            <EmptyState
              icon={warningIcon}
              title="No se pudieron cargar los clientes"
              description={describeApiError(clients.error)}
              action={
                <Button variant="secondary" onClick={() => void clients.refetch()} isLoading={clients.isFetching}>
                  Reintentar
                </Button>
              }
            />
          )}

          {result && result.items.length === 0 && (
            <EmptyState
              icon={isFiltered ? searchIcon : buildingIcon}
              title={isFiltered ? 'Sin resultados' : 'Aún no hay clientes'}
              description={
                isFiltered
                  ? 'Ningún cliente coincide con los filtros. Revisa el nombre, el documento o el estado.'
                  : 'Registra a las personas o empresas a las que les cobras para poder emitirles cuentas de cobro.'
              }
              action={
                isFiltered ? (
                  <Button variant="secondary" onClick={clearFilters}>
                    Limpiar filtros
                  </Button>
                ) : (
                  <Link to={newClientPath} className={createLinkClassName}>
                    {plusIcon}
                    Crear cliente
                  </Link>
                )
              }
            />
          )}

          {result && result.items.length > 0 && (
            <div className={cn('transition-opacity', isRefreshing && 'opacity-60')} aria-busy={isRefreshing}>
              <div className="hidden md:block">
                <ClientsTable
                  clients={result.items}
                  sort={filter}
                  onSort={(field) => applyFilter(toggleSort(filter, field))}
                  renderActions={renderActions}
                />
              </div>
              <div className="md:hidden">
                <ClientCardList clients={result.items} renderActions={renderActions} />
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
              pageSizeOptions={clientPageSizeOptions}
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

const searchIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6">
    <path fillRule="evenodd" d="M9 3.5a5.5 5.5 0 1 0 3.4 9.83l3.13 3.14a.75.75 0 1 0 1.06-1.06l-3.13-3.14A5.5 5.5 0 0 0 9 3.5ZM5 9a4 4 0 1 1 8 0 4 4 0 0 1-8 0Z" clipRule="evenodd" />
  </svg>
)

const buildingIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6">
    <path fillRule="evenodd" d="M4 16.5v-13h-.25a.75.75 0 0 1 0-1.5h12.5a.75.75 0 0 1 0 1.5H16v13h.25a.75.75 0 0 1 0 1.5h-3.5a.75.75 0 0 1-.75-.75v-2.5a.75.75 0 0 0-.75-.75h-2.5a.75.75 0 0 0-.75.75v2.5a.75.75 0 0 1-.75.75h-3.5a.75.75 0 0 1 0-1.5H4Zm3-11a.5.5 0 0 1 .5-.5h1a.5.5 0 0 1 .5.5v1a.5.5 0 0 1-.5.5h-1a.5.5 0 0 1-.5-.5v-1ZM7.5 9a.5.5 0 0 0-.5.5v1a.5.5 0 0 0 .5.5h1a.5.5 0 0 0 .5-.5v-1a.5.5 0 0 0-.5-.5h-1ZM11 5.5a.5.5 0 0 1 .5-.5h1a.5.5 0 0 1 .5.5v1a.5.5 0 0 1-.5.5h-1a.5.5 0 0 1-.5-.5v-1Zm.5 3.5a.5.5 0 0 0-.5.5v1a.5.5 0 0 0 .5.5h1a.5.5 0 0 0 .5-.5v-1a.5.5 0 0 0-.5-.5h-1Z" clipRule="evenodd" />
  </svg>
)

const warningIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6 text-red-500">
    <path fillRule="evenodd" d="M8.49 2.87c.66-1.16 2.36-1.16 3.02 0l6.28 11.04c.66 1.16-.18 2.59-1.51 2.59H3.72c-1.33 0-2.17-1.43-1.51-2.59L8.49 2.87ZM10 6a.75.75 0 0 1 .75.75v3.5a.75.75 0 0 1-1.5 0v-3.5A.75.75 0 0 1 10 6Zm0 9a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z" clipRule="evenodd" />
  </svg>
)

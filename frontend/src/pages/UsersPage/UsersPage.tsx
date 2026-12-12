import { useEffect, useState } from 'react'
import { Link, useParams, useSearchParams } from 'react-router'
import { isSessionEmail, useSession } from '@/entities/session'
import { UserCardList, UsersListSkeleton, UsersTable, useTenantUsers, type TenantUser, type UserListFilter } from '@/entities/user'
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
  readUserListFilter,
  roleOptions,
  sortOptions,
  statusOptions,
  toggleSort,
  toStatusOption,
  toUserListParams,
  userPageSizeOptions,
  withRole,
  withSortField,
} from './user-list-params'
import { UserRowActions } from './UserRowActions'

const typingDelayMs = 250

const createLinkClassName =
  'inline-flex h-10 items-center gap-2 rounded-lg bg-indigo-600 px-4 text-sm font-medium text-white shadow-sm transition-colors hover:bg-indigo-500 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600'

export function UsersPage() {
  const { tenantId = '' } = useParams()
  const session = useSession()
  const workspace = useMyWorkspace(tenantId)
  const [searchParams, setSearchParams] = useSearchParams()
  const filter = readUserListFilter(searchParams)
  const [searchInput, setSearchInput] = useState(filter.search)
  const debouncedSearch = useDebouncedValue(searchInput.trim(), typingDelayMs)
  const users = useTenantUsers(tenantId, filter)
  const isTypingSettled = debouncedSearch === searchInput.trim()
  useDocumentTitle(workspace.data ? `Usuarios · ${workspace.data.display_name}` : 'Usuarios')

  useEffect(() => {
    const current = readUserListFilter(searchParams)
    if (isTypingSettled && debouncedSearch !== current.search) {
      setSearchParams(toUserListParams({ ...current, search: debouncedSearch, page: 1 }), { replace: true })
    }
  }, [isTypingSettled, debouncedSearch, searchParams, setSearchParams])

  function applyFilter(next: UserListFilter, replace = false) {
    setSearchParams(toUserListParams(next), { replace })
  }

  function clearFilters() {
    setSearchInput('')
    applyFilter({ ...filter, search: '', role: null, isActive: null, page: 1 })
  }

  const isSelf = (user: TenantUser) => isSessionEmail(session, user.email)
  const renderActions = (user: TenantUser) => (
    <UserRowActions tenantId={tenantId} user={user} isSelf={isSelf(user)} />
  )

  const newUserPath = `/workspaces/${tenantId}/users/new`
  const result = users.data?.results
  const isFiltered = hasActiveFilters(filter)
  const isRefreshing = users.isPlaceholderData && users.isFetching

  return (
    <div>
      <PageHeader
        title="Usuarios"
        description={
          <span aria-live="polite">
            {result
              ? `${result.total_count} ${result.total_count === 1 ? 'usuario' : 'usuarios'}${isFiltered ? ' con los filtros aplicados' : ' con acceso a este espacio de trabajo'}.`
              : 'Personas con acceso a este espacio de trabajo y su rol.'}
          </span>
        }
        actions={
          <Link to={newUserPath} className={createLinkClassName}>
            {plusIcon}
            Nuevo usuario
          </Link>
        }
      />

      <section aria-label="Listado de usuarios" className="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-sm">
        <div className="space-y-3 border-b border-slate-200 bg-white p-4">
          <div className="flex flex-col gap-3 lg:flex-row lg:items-center">
            <SearchInput
              aria-label="Buscar usuarios"
              placeholder="Buscar por nombre o correo"
              value={searchInput}
              onValueChange={setSearchInput}
              clearLabel="Borrar búsqueda"
              maxLength={254}
              className="flex-1"
            />
            <CompactSelect
              aria-label="Filtrar por rol"
              value={filter.role ?? ''}
              onChange={(event) => applyFilter(withRole(filter, event.target.value))}
            >
              {roleOptions.map((option) => (
                <option key={option.value} value={option.value}>
                  {option.label}
                </option>
              ))}
            </CompactSelect>
            <SegmentedControl
              label="Estado"
              value={toStatusOption(filter.isActive)}
              options={statusOptions}
              onChange={(option) => applyFilter({ ...filter, isActive: fromStatusOption(option), page: 1 })}
            />
          </div>

          <div className="flex flex-wrap items-center justify-between gap-2 text-sm">
            <div className="flex items-center gap-2 md:hidden">
              <label htmlFor="user-sort" className="text-slate-500">
                Ordenar por
              </label>
              <CompactSelect id="user-sort" value={filter.sortBy} onChange={(event) => applyFilter(withSortField(filter, event.target.value))}>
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

          {users.isPending && <UsersListSkeleton rows={6} />}

          {users.isError && (
            <EmptyState
              icon={warningIcon}
              title="No se pudieron cargar los usuarios"
              description={describeApiError(users.error)}
              action={
                <Button variant="secondary" onClick={() => void users.refetch()} isLoading={users.isFetching}>
                  Reintentar
                </Button>
              }
            />
          )}

          {result && result.items.length === 0 && (
            <EmptyState
              icon={isFiltered ? searchIcon : usersIcon}
              title={isFiltered ? 'Sin resultados' : 'Aún no hay usuarios'}
              description={
                isFiltered
                  ? 'Ningún usuario coincide con los filtros. Revisa el nombre, el correo, el rol o el estado.'
                  : 'Crea los usuarios de tu equipo para que empiecen a cotizar.'
              }
              action={
                isFiltered ? (
                  <Button variant="secondary" onClick={clearFilters}>
                    Limpiar filtros
                  </Button>
                ) : (
                  <Link to={newUserPath} className={createLinkClassName}>
                    {plusIcon}
                    Crear usuario
                  </Link>
                )
              }
            />
          )}

          {result && result.items.length > 0 && (
            <div className={cn('transition-opacity', isRefreshing && 'opacity-60')} aria-busy={isRefreshing}>
              <div className="hidden md:block">
                <UsersTable
                  users={result.items}
                  sort={filter}
                  onSort={(field) => applyFilter(toggleSort(filter, field))}
                  isSelf={isSelf}
                  renderActions={renderActions}
                />
              </div>
              <div className="md:hidden">
                <UserCardList users={result.items} isSelf={isSelf} renderActions={renderActions} />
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
              pageSizeOptions={userPageSizeOptions}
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

const usersIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6">
    <path d="M7 8a3 3 0 1 0 0-6 3 3 0 0 0 0 6ZM14.5 9a2.5 2.5 0 1 0 0-5 2.5 2.5 0 0 0 0 5ZM1.615 16.428a1.224 1.224 0 0 1-.569-1.175 6.002 6.002 0 0 1 11.908 0c.058.467-.172.92-.57 1.174A9.953 9.953 0 0 1 7 18a9.953 9.953 0 0 1-5.385-1.572ZM14.5 16h-.106c.07-.297.088-.611.048-.933a7.47 7.47 0 0 0-1.588-3.755 4.502 4.502 0 0 1 5.874 2.636.818.818 0 0 1-.36.98A7.465 7.465 0 0 1 14.5 16Z" />
  </svg>
)

const warningIcon = (
  <svg viewBox="0 0 20 20" fill="currentColor" className="size-6 text-red-500">
    <path fillRule="evenodd" d="M8.49 2.87c.66-1.16 2.36-1.16 3.02 0l6.28 11.04c.66 1.16-.18 2.59-1.51 2.59H3.72c-1.33 0-2.17-1.43-1.51-2.59L8.49 2.87ZM10 6a.75.75 0 0 1 .75.75v3.5a.75.75 0 0 1-1.5 0v-3.5A.75.75 0 0 1 10 6Zm0 9a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z" clipRule="evenodd" />
  </svg>
)

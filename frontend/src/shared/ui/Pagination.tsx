import { cn } from '@/shared/lib/cn'
import { pageRange } from '@/shared/lib/page-range'
import { CompactSelect } from './CompactSelect'

interface PaginationProps {
  page: number
  totalPages: number
  totalCount: number
  pageSize: number
  pageSizeOptions: readonly number[]
  onPageChange: (page: number) => void
  onPageSizeChange: (pageSize: number) => void
}

const segmentClassName =
  'relative inline-flex h-9 min-w-9 items-center justify-center px-3 text-sm font-medium ring-1 ring-inset ring-slate-300 transition-colors first:rounded-l-lg last:rounded-r-lg focus-visible:z-20 focus-visible:outline-2 focus-visible:outline-offset-0 focus-visible:outline-indigo-600 disabled:cursor-not-allowed disabled:text-slate-300'

export function Pagination({ page, totalPages, totalCount, pageSize, pageSizeOptions, onPageChange, onPageSizeChange }: PaginationProps) {
  const lastPage = Math.max(totalPages, 1)
  const firstItem = totalCount === 0 ? 0 : (page - 1) * pageSize + 1
  const lastItem = Math.min(page * pageSize, totalCount)

  return (
    <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
      <p className="text-sm text-slate-600">
        Mostrando <span className="font-semibold text-slate-900">{firstItem}</span> a{' '}
        <span className="font-semibold text-slate-900">{lastItem}</span> de{' '}
        <span className="font-semibold text-slate-900">{totalCount}</span> resultados
      </p>

      <div className="flex flex-wrap items-center gap-x-6 gap-y-3">
        <label className="flex items-center gap-2 text-sm text-slate-600">
          Filas por página
          <CompactSelect value={pageSize} onChange={(event) => onPageSizeChange(Number(event.target.value))}>
            {pageSizeOptions.map((option) => (
              <option key={option} value={option}>
                {option}
              </option>
            ))}
          </CompactSelect>
        </label>

        <nav aria-label="Paginación" className="isolate inline-flex -space-x-px rounded-lg bg-white shadow-xs">
          <button
            type="button"
            className={cn(segmentClassName, 'gap-1 text-slate-600 hover:bg-slate-50')}
            disabled={page <= 1}
            onClick={() => onPageChange(page - 1)}
            aria-label="Página anterior"
          >
            <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-4">
              <path fillRule="evenodd" d="M12.8 5.2a.75.75 0 0 1 0 1.06L9.06 10l3.74 3.74a.75.75 0 1 1-1.06 1.06l-4.27-4.27a.75.75 0 0 1 0-1.06l4.27-4.27a.75.75 0 0 1 1.06 0Z" clipRule="evenodd" />
            </svg>
            <span className="hidden sm:inline">Anterior</span>
          </button>
          {pageRange(page, lastPage).map((item, index) =>
            item === 'gap' ? (
              <span key={`gap-${index}`} className={cn(segmentClassName, 'text-slate-400')} aria-hidden="true">
                …
              </span>
            ) : (
              <button
                key={item}
                type="button"
                aria-current={item === page ? 'page' : undefined}
                aria-label={`Página ${item}`}
                onClick={() => onPageChange(item)}
                className={cn(
                  segmentClassName,
                  item === page ? 'z-10 bg-indigo-600 text-white ring-indigo-600' : 'text-slate-700 hover:bg-slate-50',
                )}
              >
                {item}
              </button>
            ),
          )}
          <button
            type="button"
            className={cn(segmentClassName, 'gap-1 text-slate-600 hover:bg-slate-50')}
            disabled={page >= lastPage}
            onClick={() => onPageChange(page + 1)}
            aria-label="Página siguiente"
          >
            <span className="hidden sm:inline">Siguiente</span>
            <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-4">
              <path fillRule="evenodd" d="M7.2 14.8a.75.75 0 0 1 0-1.06L10.94 10 7.2 6.26a.75.75 0 1 1 1.06-1.06l4.27 4.27a.75.75 0 0 1 0 1.06l-4.27 4.27a.75.75 0 0 1-1.06 0Z" clipRule="evenodd" />
            </svg>
          </button>
        </nav>
      </div>
    </div>
  )
}

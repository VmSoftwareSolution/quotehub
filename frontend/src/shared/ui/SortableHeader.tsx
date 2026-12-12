import type { SortOrder } from '@/shared/api'
import { cn } from '@/shared/lib/cn'

interface SortableHeaderProps {
  label: string
  isActive: boolean
  sortOrder: SortOrder
  onSort: () => void
}

const ariaSort: Record<SortOrder, 'ascending' | 'descending'> = { asc: 'ascending', desc: 'descending' }

export function SortableHeader({ label, isActive, sortOrder, onSort }: SortableHeaderProps) {
  return (
    <th scope="col" aria-sort={isActive ? ariaSort[sortOrder] : 'none'} className="px-4 py-3">
      <button
        type="button"
        onClick={onSort}
        className={cn(
          'inline-flex items-center gap-1 uppercase tracking-wide transition-colors hover:text-slate-900',
          isActive && 'text-slate-900',
        )}
      >
        {label}
        <svg
          viewBox="0 0 20 20"
          fill="currentColor"
          aria-hidden="true"
          className={cn('size-3.5 transition-transform', isActive ? 'opacity-100' : 'opacity-30', isActive && sortOrder === 'desc' && 'rotate-180')}
        >
          <path d="M10 5l5 6H5l5-6Z" />
        </svg>
      </button>
    </th>
  )
}

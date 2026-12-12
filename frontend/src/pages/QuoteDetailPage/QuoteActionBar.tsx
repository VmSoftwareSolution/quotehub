import { Link } from 'react-router'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/Button'
import { DropdownMenu, menuItemClassName } from '@/shared/ui/DropdownMenu'
import type { QuoteAction } from './quote-actions'

const editLinkClassName =
  'inline-flex h-10 items-center justify-center gap-2 rounded-lg bg-white px-4 text-sm font-medium text-slate-700 shadow-sm ring-1 ring-inset ring-slate-300 transition-colors hover:bg-slate-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-slate-400'

interface QuoteActionBarProps {
  actions: readonly QuoteAction[]
  editPath: string | null
  disabled: boolean
  hint: string | null
  layout?: 'row' | 'stack'
}

export function QuoteActionBar({ actions, editPath, disabled, hint, layout = 'row' }: QuoteActionBarProps) {
  const isStack = layout === 'stack'
  const primary = actions.find((action) => action.tone !== 'danger') ?? null
  const secondary = actions.filter((action) => action !== primary)
  const hasActions = primary !== null || secondary.length > 0 || editPath !== null

  return (
    <section aria-label="Acciones de la cuenta de cobro" className="rounded-2xl border border-slate-200 bg-white p-4 shadow-sm sm:p-5">
      {hasActions ? (
        <div className={cn('flex flex-col gap-3', !isStack && 'sm:flex-row sm:flex-wrap sm:items-center')}>
          {primary && (
            <Button onClick={primary.onSelect} isLoading={primary.isPending} disabled={disabled} className={isStack ? 'w-full' : 'sm:min-w-44'}>
              {primary.label}
            </Button>
          )}
          {editPath &&
            (disabled ? (
              <Button variant="secondary" disabled>
                Editar
              </Button>
            ) : (
              <Link to={editPath} className={editLinkClassName}>
                Editar
              </Link>
            ))}
          {secondary.length > 0 && disabled && (
            <Button variant="secondary" disabled>
              Más acciones
            </Button>
          )}
          {secondary.length > 0 && !disabled && (
            <DropdownMenu
              label="Más acciones"
              align="start"
              triggerClassName={cn(editLinkClassName, 'w-full', !isStack && 'sm:w-auto')}
              trigger={
                <>
                  Más acciones
                  <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-4 text-slate-400">
                    <path fillRule="evenodd" d="M5.22 8.22a.75.75 0 0 1 1.06 0L10 11.94l3.72-3.72a.75.75 0 1 1 1.06 1.06l-4.25 4.25a.75.75 0 0 1-1.06 0L5.22 9.28a.75.75 0 0 1 0-1.06Z" clipRule="evenodd" />
                  </svg>
                </>
              }
            >
              {(close) =>
                secondary.map((action, index) => (
                  <button
                    key={action.id}
                    type="button"
                    role="menuitem"
                    disabled={action.isPending}
                    className={cn(
                      menuItemClassName,
                      action.tone === 'danger' && 'text-red-600 hover:bg-red-50 hover:text-red-700',
                      action.tone === 'danger' && index > 0 && 'border-t border-slate-100',
                    )}
                    onClick={() => {
                      close()
                      action.onSelect()
                    }}
                  >
                    {action.isPending ? `${action.label}…` : action.label}
                  </button>
                ))
              }
            </DropdownMenu>
          )}
        </div>
      ) : (
        <p className="text-sm text-slate-500">No hay acciones disponibles para esta cuenta de cobro.</p>
      )}
      {hint && <p className="mt-3 text-xs text-slate-500">{hint}</p>}
    </section>
  )
}

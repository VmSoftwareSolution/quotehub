export interface ActiveFilterChip {
  id: string
  label: string
  onRemove: () => void
}

interface ActiveFilterChipsProps {
  chips: readonly ActiveFilterChip[]
  onClearAll: () => void
}

export function ActiveFilterChips({ chips, onClearAll }: ActiveFilterChipsProps) {
  if (chips.length === 0) {
    return null
  }

  return (
    <ul aria-label="Filtros aplicados" className="flex flex-wrap items-center gap-2">
      {chips.map((chip) => (
        <li key={chip.id}>
          <span className="inline-flex h-7 items-center gap-1 rounded-full bg-indigo-50 pl-3 pr-1 text-xs font-medium text-indigo-700 ring-1 ring-inset ring-indigo-200">
            <span className="max-w-64 truncate">{chip.label}</span>
            <button
              type="button"
              onClick={chip.onRemove}
              aria-label={`Quitar filtro: ${chip.label}`}
              className="grid size-5 place-items-center rounded-full text-indigo-500 transition-colors hover:bg-indigo-100 hover:text-indigo-800 focus-visible:outline-2 focus-visible:outline-indigo-600"
            >
              <svg viewBox="0 0 16 16" fill="currentColor" aria-hidden="true" className="size-3">
                <path d="M5.28 4.22a.75.75 0 0 0-1.06 1.06L6.94 8l-2.72 2.72a.75.75 0 1 0 1.06 1.06L8 9.06l2.72 2.72a.75.75 0 1 0 1.06-1.06L9.06 8l2.72-2.72a.75.75 0 0 0-1.06-1.06L8 6.94 5.28 4.22Z" />
              </svg>
            </button>
          </span>
        </li>
      ))}
      <li>
        <button
          type="button"
          onClick={onClearAll}
          className="h-7 rounded-full px-2 text-xs font-medium text-slate-500 underline-offset-2 hover:text-slate-800 hover:underline focus-visible:outline-2 focus-visible:outline-indigo-600"
        >
          Limpiar todo
        </button>
      </li>
    </ul>
  )
}

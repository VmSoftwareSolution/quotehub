import { useState } from 'react'
import type { QuoteReasonOption } from '@/entities/quote-reason'
import { cn } from '@/shared/lib/cn'
import { inputClassName } from '@/shared/ui/field-styles'
import { AmountInput } from './AmountInput'
import { datePresets, matchesPreset, type DateRange } from './date-presets'
import type { AdvancedFilter } from './quote-list-params'

interface QuoteFiltersPanelProps {
  id: string
  filter: AdvancedFilter
  quoteReasons: readonly QuoteReasonOption[]
  onChange: (next: Partial<AdvancedFilter>) => void
}

function orderedDates(from: string, to: string): DateRange {
  return from && to && from > to ? { from: to, to: from } : { from, to }
}

function orderedAmounts(min: number | null, max: number | null): Pick<AdvancedFilter, 'amountMin' | 'amountMax'> {
  return min !== null && max !== null && min > max ? { amountMin: max, amountMax: min } : { amountMin: min, amountMax: max }
}

const groupLabelClassName = 'text-xs font-semibold uppercase tracking-wide text-slate-500'

export function QuoteFiltersPanel({ id, filter, quoteReasons, onChange }: QuoteFiltersPanelProps) {
  const [today] = useState(() => new Date())
  const dateRange = { from: filter.issuedFrom, to: filter.issuedTo }

  function changeDates(range: DateRange) {
    const ordered = orderedDates(range.from, range.to)
    onChange({ issuedFrom: ordered.from, issuedTo: ordered.to })
  }

  return (
    <div id={id} className="grid gap-5 rounded-xl border border-slate-200 bg-slate-50/70 p-4 lg:grid-cols-[minmax(0,1.3fr)_minmax(0,1fr)_minmax(0,1fr)]">
      <fieldset className="min-w-0 space-y-2">
        <legend className={groupLabelClassName}>Fecha de emisión</legend>
        <div className="flex flex-wrap gap-1.5">
          {datePresets.map((preset) => {
            const isSelected = matchesPreset(preset, dateRange, today)
            return (
              <button
                key={preset.id}
                type="button"
                aria-pressed={isSelected}
                onClick={() => changeDates(isSelected ? { from: '', to: '' } : preset.range(today))}
                className={cn(
                  'h-7 rounded-full px-2.5 text-xs font-medium ring-1 ring-inset transition-colors focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600',
                  isSelected ? 'bg-indigo-50 text-indigo-700 ring-indigo-300' : 'bg-white text-slate-600 ring-slate-300 hover:bg-slate-100',
                )}
              >
                {preset.label}
              </button>
            )
          })}
        </div>
        <div className="flex gap-2">
          <div className="min-w-0 flex-1">
            <label htmlFor={`${id}-from`} className="mb-1 block text-xs font-medium text-slate-500">
              Desde
            </label>
            <input
              id={`${id}-from`}
              type="date"
              value={filter.issuedFrom}
              max={filter.issuedTo || undefined}
              onChange={(event) => changeDates({ ...dateRange, from: event.target.value })}
              className={inputClassName}
            />
          </div>
          <div className="min-w-0 flex-1">
            <label htmlFor={`${id}-to`} className="mb-1 block text-xs font-medium text-slate-500">
              Hasta
            </label>
            <input
              id={`${id}-to`}
              type="date"
              value={filter.issuedTo}
              min={filter.issuedFrom || undefined}
              onChange={(event) => changeDates({ ...dateRange, to: event.target.value })}
              className={inputClassName}
            />
          </div>
        </div>
      </fieldset>

      <fieldset className="min-w-0 space-y-2">
        <legend className={groupLabelClassName}>Valor</legend>
        <div className="flex gap-2 lg:pt-9">
          <AmountInput
            id={`${id}-amount-min`}
            label="Mínimo"
            placeholder="0"
            value={filter.amountMin}
            onCommit={(amountMin) => onChange(orderedAmounts(amountMin, filter.amountMax))}
          />
          <AmountInput
            id={`${id}-amount-max`}
            label="Máximo"
            placeholder="Sin límite"
            value={filter.amountMax}
            onCommit={(amountMax) => onChange(orderedAmounts(filter.amountMin, amountMax))}
          />
        </div>
      </fieldset>

      <fieldset className="min-w-0 space-y-2">
        <legend className={groupLabelClassName}>Concepto</legend>
        <div className="lg:pt-9">
          <label htmlFor={`${id}-reason`} className="mb-1 block text-xs font-medium text-slate-500">
            Motivo de la cuenta
          </label>
          <select
            id={`${id}-reason`}
            value={filter.quoteReasonId ?? ''}
            onChange={(event) => onChange({ quoteReasonId: event.target.value || null })}
            className={cn(inputClassName, 'appearance-auto')}
          >
            <option value="">Todos los conceptos</option>
            {quoteReasons.map((reason) => (
              <option key={reason.id} value={reason.id}>
                {reason.label}
              </option>
            ))}
          </select>
        </div>
      </fieldset>
    </div>
  )
}

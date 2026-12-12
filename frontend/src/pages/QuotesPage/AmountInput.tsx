import { useState, type KeyboardEvent } from 'react'
import { cn } from '@/shared/lib/cn'
import { inputClassName } from '@/shared/ui/field-styles'

const groupedNumber = new Intl.NumberFormat('es-CO', { maximumFractionDigits: 0 })

function toDisplay(value: number | null): string {
  return value === null ? '' : groupedNumber.format(value)
}

function toAmount(text: string): number | null {
  const digits = text.replace(/\D/g, '')
  return digits ? Number(digits) : null
}

interface AmountInputProps {
  id: string
  label: string
  placeholder: string
  value: number | null
  onCommit: (value: number | null) => void
}

export function AmountInput({ id, label, placeholder, value, onCommit }: AmountInputProps) {
  const [text, setText] = useState(toDisplay(value))
  const [syncedValue, setSyncedValue] = useState(value)

  if (syncedValue !== value) {
    setSyncedValue(value)
    setText(toDisplay(value))
  }

  function commit() {
    const amount = toAmount(text)
    setText(toDisplay(amount))
    if (amount !== value) {
      onCommit(amount)
    }
  }

  function handleKeyDown(event: KeyboardEvent<HTMLInputElement>) {
    if (event.key === 'Enter') {
      event.preventDefault()
      commit()
    }
  }

  return (
    <div className="min-w-0 flex-1">
      <label htmlFor={id} className="mb-1 block text-xs font-medium text-slate-500">
        {label}
      </label>
      <div className="relative">
        <span aria-hidden="true" className="pointer-events-none absolute left-3 top-1/2 -translate-y-1/2 text-sm text-slate-400">
          $
        </span>
        <input
          id={id}
          type="text"
          inputMode="numeric"
          autoComplete="off"
          placeholder={placeholder}
          value={text}
          onChange={(event) => setText(toDisplay(toAmount(event.target.value)))}
          onBlur={commit}
          onKeyDown={handleKeyDown}
          className={cn(inputClassName, 'pl-7 tabular-nums')}
        />
      </div>
    </div>
  )
}

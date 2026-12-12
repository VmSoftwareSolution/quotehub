import type { QuoteOption } from '@/entities/quote'

export function withCurrentOption(options: QuoteOption[], current: QuoteOption, isActive: boolean): QuoteOption[] {
  if (options.some((option) => option.id === current.id)) {
    return options
  }
  return [{ id: current.id, label: isActive ? current.label : `${current.label} (inactivo)` }, ...options]
}

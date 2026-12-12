export interface DateRange {
  from: string
  to: string
}

interface DatePreset {
  id: string
  label: string
  range: (today: Date) => DateRange
}

function pad(value: number): string {
  return String(value).padStart(2, '0')
}

function toIsoDate(date: Date): string {
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`
}

function daysBefore(date: Date, days: number): Date {
  return new Date(date.getFullYear(), date.getMonth(), date.getDate() - days)
}

export const datePresets: readonly DatePreset[] = [
  {
    id: 'this-month',
    label: 'Este mes',
    range: (today) => ({ from: toIsoDate(new Date(today.getFullYear(), today.getMonth(), 1)), to: toIsoDate(today) }),
  },
  {
    id: 'last-month',
    label: 'Mes pasado',
    range: (today) => ({
      from: toIsoDate(new Date(today.getFullYear(), today.getMonth() - 1, 1)),
      to: toIsoDate(new Date(today.getFullYear(), today.getMonth(), 0)),
    }),
  },
  {
    id: 'last-30-days',
    label: 'Últimos 30 días',
    range: (today) => ({ from: toIsoDate(daysBefore(today, 29)), to: toIsoDate(today) }),
  },
  {
    id: 'this-year',
    label: 'Este año',
    range: (today) => ({ from: toIsoDate(new Date(today.getFullYear(), 0, 1)), to: toIsoDate(today) }),
  },
]

export function matchesPreset(preset: DatePreset, range: DateRange, today: Date): boolean {
  const presetRange = preset.range(today)
  return presetRange.from === range.from && presetRange.to === range.to
}

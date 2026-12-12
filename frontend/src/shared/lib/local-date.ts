const isoDatePattern = /^(\d{4})-(\d{2})-(\d{2})$/

const dateFormat = new Intl.DateTimeFormat('es-CO', { dateStyle: 'medium' })
const longDateFormat = new Intl.DateTimeFormat('es-CO', { dateStyle: 'long' })
const dateTimeFormat = new Intl.DateTimeFormat('es-CO', { dateStyle: 'medium', timeStyle: 'short' })

function pad(value: number): string {
  return String(value).padStart(2, '0')
}

export function todayIsoDate(): string {
  const now = new Date()
  return `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}`
}

function parseIsoDate(value: string): Date | null {
  const match = isoDatePattern.exec(value)
  return match ? new Date(Number(match[1]), Number(match[2]) - 1, Number(match[3])) : null
}

export function formatIsoDate(value: string, style: 'medium' | 'long' = 'medium'): string {
  const date = parseIsoDate(value)
  if (!date) {
    return value
  }
  return style === 'long' ? longDateFormat.format(date) : dateFormat.format(date)
}

export function formatDateTime(value: string): string {
  return dateTimeFormat.format(new Date(value))
}

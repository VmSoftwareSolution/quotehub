import type { ReactNode } from 'react'
import { cn } from '@/shared/lib/cn'

type AlertTone = 'error' | 'success' | 'info'

const tones: Record<AlertTone, string> = {
  error: 'border-red-200 bg-red-50 text-red-800',
  success: 'border-emerald-200 bg-emerald-50 text-emerald-800',
  info: 'border-sky-200 bg-sky-50 text-sky-800',
}

interface AlertProps {
  tone: AlertTone
  title: string
  children?: ReactNode
  className?: string
}

export function Alert({ tone, title, children, className }: AlertProps) {
  return (
    <div role={tone === 'error' ? 'alert' : 'status'} className={cn('rounded-xl border px-4 py-3 text-sm', tones[tone], className)}>
      <p className="font-medium">{title}</p>
      {children && <div className="mt-1 opacity-90">{children}</div>}
    </div>
  )
}

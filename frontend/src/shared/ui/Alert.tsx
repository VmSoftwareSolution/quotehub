import type { ReactNode } from 'react'
import { cn } from '@/shared/lib/cn'
import { StatusIcon, type StatusTone } from './StatusIcon'

const tones: Record<StatusTone, { box: string; icon: string }> = {
  error: { box: 'border-red-200 bg-red-50 text-red-800', icon: 'text-red-500' },
  success: { box: 'border-emerald-200 bg-emerald-50 text-emerald-800', icon: 'text-emerald-500' },
  info: { box: 'border-sky-200 bg-sky-50 text-sky-800', icon: 'text-sky-500' },
  warning: { box: 'border-amber-200 bg-amber-50 text-amber-900', icon: 'text-amber-500' },
}

interface AlertProps {
  tone: StatusTone
  title: string
  children?: ReactNode
  className?: string
}

export function Alert({ tone, title, children, className }: AlertProps) {
  return (
    <div role={tone === 'error' ? 'alert' : 'status'} className={cn('flex gap-3 rounded-xl border px-4 py-3 text-sm', tones[tone].box, className)}>
      <StatusIcon tone={tone} className={tones[tone].icon} />
      <div className="min-w-0 flex-1">
        <p className="font-medium">{title}</p>
        {children && <div className="mt-1 opacity-90">{children}</div>}
      </div>
    </div>
  )
}

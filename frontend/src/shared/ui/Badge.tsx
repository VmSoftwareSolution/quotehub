import type { ReactNode } from 'react'
import { cn } from '@/shared/lib/cn'

type BadgeTone = 'indigo' | 'emerald' | 'slate'

const tones: Record<BadgeTone, string> = {
  indigo: 'bg-indigo-50 text-indigo-700 ring-indigo-600/15',
  emerald: 'bg-emerald-50 text-emerald-700 ring-emerald-600/20',
  slate: 'bg-slate-100 text-slate-600 ring-slate-500/20',
}

const dotTones: Record<BadgeTone, string> = {
  indigo: 'bg-indigo-500',
  emerald: 'bg-emerald-500',
  slate: 'bg-slate-400',
}

interface BadgeProps {
  children: ReactNode
  tone?: BadgeTone
  withDot?: boolean
}

export function Badge({ children, tone = 'indigo', withDot = false }: BadgeProps) {
  return (
    <span
      className={cn(
        'inline-flex items-center gap-1.5 rounded-full px-2 py-0.5 text-xs font-medium ring-1 ring-inset',
        tones[tone],
      )}
    >
      {withDot && <span aria-hidden="true" className={cn('size-1.5 rounded-full', dotTones[tone])} />}
      {children}
    </span>
  )
}

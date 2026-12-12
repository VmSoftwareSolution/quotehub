import type { ReactNode } from 'react'
import { cn } from '@/shared/lib/cn'

export type BadgeTone = 'indigo' | 'emerald' | 'slate' | 'amber' | 'sky' | 'violet' | 'teal' | 'cyan' | 'red'

const tones: Record<BadgeTone, string> = {
  indigo: 'bg-indigo-50 text-indigo-700 ring-indigo-600/15',
  emerald: 'bg-emerald-50 text-emerald-700 ring-emerald-600/20',
  slate: 'bg-slate-100 text-slate-600 ring-slate-500/20',
  amber: 'bg-amber-50 text-amber-800 ring-amber-600/20',
  sky: 'bg-sky-50 text-sky-700 ring-sky-600/20',
  violet: 'bg-violet-50 text-violet-700 ring-violet-600/20',
  teal: 'bg-teal-50 text-teal-700 ring-teal-600/20',
  cyan: 'bg-cyan-50 text-cyan-700 ring-cyan-600/20',
  red: 'bg-red-50 text-red-700 ring-red-600/20',
}

const dotTones: Record<BadgeTone, string> = {
  indigo: 'bg-indigo-500',
  emerald: 'bg-emerald-500',
  slate: 'bg-slate-400',
  amber: 'bg-amber-500',
  sky: 'bg-sky-500',
  violet: 'bg-violet-500',
  teal: 'bg-teal-500',
  cyan: 'bg-cyan-500',
  red: 'bg-red-500',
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

import type { ReactNode } from 'react'
import { Spinner } from './Spinner'

interface FullPageMessageProps {
  title: string
  description?: string
  isLoading?: boolean
  action?: ReactNode
}

export function FullPageMessage({ title, description, isLoading = false, action }: FullPageMessageProps) {
  return (
    <div className="grid min-h-dvh place-items-center bg-slate-50 p-6">
      <div className="flex max-w-sm flex-col items-center gap-3 text-center">
        {isLoading && <Spinner className="size-8 text-indigo-600" />}
        <h1 className="text-lg font-semibold text-slate-900">{title}</h1>
        {description && <p className="text-sm text-slate-500">{description}</p>}
        {action}
      </div>
    </div>
  )
}

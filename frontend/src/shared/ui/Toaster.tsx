import { useSyncExternalStore } from 'react'
import { dismissToast, getToasts, subscribeToToasts, type ToastTone } from '@/shared/lib/toast'
import { StatusIcon } from './StatusIcon'

const iconTones: Record<ToastTone, string> = {
  success: 'text-emerald-500',
  error: 'text-red-500',
  info: 'text-sky-500',
}

export function Toaster() {
  const toasts = useSyncExternalStore(subscribeToToasts, getToasts)

  return (
    <div
      aria-live="polite"
      className="pointer-events-none fixed inset-x-0 bottom-0 z-50 flex flex-col items-center gap-2 p-4 sm:inset-x-auto sm:right-0 sm:top-16 sm:bottom-auto sm:items-end sm:p-6"
    >
      {toasts.map((toast) => (
        <div
          key={toast.id}
          role={toast.tone === 'error' ? 'alert' : 'status'}
          className="pointer-events-auto flex w-full max-w-sm items-start gap-3 rounded-xl border border-slate-200 bg-white p-4 text-sm shadow-lg ring-1 ring-black/5 animate-[toast-in_180ms_ease-out]"
        >
          <StatusIcon tone={toast.tone} className={iconTones[toast.tone]} />
          <div className="min-w-0 flex-1">
            <p className="font-medium text-slate-900">{toast.title}</p>
            {toast.description && <p className="mt-1 text-slate-600">{toast.description}</p>}
          </div>
          <button
            type="button"
            onClick={() => dismissToast(toast.id)}
            aria-label="Cerrar notificación"
            className="-m-1 rounded-md p-1 text-slate-400 transition-colors hover:bg-slate-100 hover:text-slate-600 focus-visible:outline-2 focus-visible:outline-indigo-600"
          >
            <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-4">
              <path d="M6.28 5.22a.75.75 0 0 0-1.06 1.06L8.94 10l-3.72 3.72a.75.75 0 1 0 1.06 1.06L10 11.06l3.72 3.72a.75.75 0 1 0 1.06-1.06L11.06 10l3.72-3.72a.75.75 0 0 0-1.06-1.06L10 8.94 6.28 5.22Z" />
            </svg>
          </button>
        </div>
      ))}
    </div>
  )
}

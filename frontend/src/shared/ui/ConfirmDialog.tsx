import { useEffect, useId, useRef, type ReactNode } from 'react'
import { Alert } from './Alert'
import { cn } from '@/shared/lib/cn'
import { Button } from './Button'

type ConfirmTone = 'danger' | 'primary'

const iconTones: Record<ConfirmTone, string> = {
  danger: 'bg-red-100 text-red-600',
  primary: 'bg-indigo-100 text-indigo-600',
}

interface ConfirmDialogProps {
  open: boolean
  tone: ConfirmTone
  title: string
  children: ReactNode
  confirmLabel: string
  cancelLabel?: string
  pendingLabel: string
  isPending: boolean
  error?: string
  onConfirm: () => void
  onClose: () => void
}

export function ConfirmDialog({
  open,
  tone,
  title,
  children,
  confirmLabel,
  cancelLabel = 'Cancelar',
  pendingLabel,
  isPending,
  error,
  onConfirm,
  onClose,
}: ConfirmDialogProps) {
  const dialogRef = useRef<HTMLDialogElement>(null)
  const titleId = useId()

  useEffect(() => {
    const dialog = dialogRef.current
    if (open && !dialog?.open) {
      dialog?.showModal()
    }
    if (!open && dialog?.open) {
      dialog.close()
    }
  }, [open])

  return (
    <dialog
      ref={dialogRef}
      aria-labelledby={titleId}
      onCancel={(event) => {
        event.preventDefault()
        if (!isPending) {
          onClose()
        }
      }}
      className="m-auto w-[calc(100%-2rem)] max-w-md rounded-2xl border border-slate-200 bg-white p-0 text-left shadow-xl backdrop:bg-slate-900/40 backdrop:backdrop-blur-[2px]"
    >
      <div className="flex gap-4 p-6">
        <span className={cn('grid size-10 shrink-0 place-items-center rounded-full', iconTones[tone])} aria-hidden="true">
          <svg viewBox="0 0 20 20" fill="currentColor" className="size-5">
            <path
              fillRule="evenodd"
              d="M8.49 2.87c.66-1.16 2.36-1.16 3.02 0l6.28 11.04c.66 1.16-.18 2.59-1.51 2.59H3.72c-1.33 0-2.17-1.43-1.51-2.59L8.49 2.87ZM10 6a.75.75 0 0 1 .75.75v3.5a.75.75 0 0 1-1.5 0v-3.5A.75.75 0 0 1 10 6Zm0 9a1 1 0 1 0 0-2 1 1 0 0 0 0 2Z"
              clipRule="evenodd"
            />
          </svg>
        </span>
        <div className="min-w-0 flex-1">
          <h2 id={titleId} className="text-base font-semibold text-slate-900">
            {title}
          </h2>
          <div className="mt-2 space-y-2 text-sm text-slate-600">{children}</div>
          {error && (
            <Alert tone="error" title="No se pudo completar la acción" className="mt-4">
              {error}
            </Alert>
          )}
        </div>
      </div>
      <div className="flex flex-col-reverse gap-3 rounded-b-2xl border-t border-slate-200 bg-slate-50 px-6 py-4 sm:flex-row sm:justify-end">
        <Button variant="secondary" onClick={onClose} disabled={isPending}>
          {cancelLabel}
        </Button>
        <Button variant={tone} onClick={onConfirm} isLoading={isPending}>
          {isPending ? pendingLabel : confirmLabel}
        </Button>
      </div>
    </dialog>
  )
}

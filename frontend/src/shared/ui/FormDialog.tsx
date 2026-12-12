import { useEffect, useId, useRef, type FormEventHandler, type ReactNode } from 'react'
import { Alert } from './Alert'
import { Button } from './Button'

interface FormDialogProps {
  open: boolean
  title: string
  description?: ReactNode
  children: ReactNode
  submitLabel: string
  submitVariant?: 'primary' | 'danger'
  pendingLabel: string
  isPending: boolean
  error?: ReactNode
  onSubmit: FormEventHandler<HTMLFormElement>
  onClose: () => void
}

export function FormDialog({
  open,
  title,
  description,
  children,
  submitLabel,
  submitVariant = 'primary',
  pendingLabel,
  isPending,
  error,
  onSubmit,
  onClose,
}: FormDialogProps) {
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
      className="m-auto w-[calc(100%-2rem)] max-w-lg rounded-2xl border border-slate-200 bg-white p-0 text-left shadow-xl backdrop:bg-slate-900/40 backdrop:backdrop-blur-[2px]"
    >
      {open && (
        <form onSubmit={onSubmit} noValidate>
          <div className="space-y-5 p-6">
            <div>
              <h2 id={titleId} className="text-base font-semibold text-slate-900">
                {title}
              </h2>
              {description && <div className="mt-1 text-sm text-slate-500">{description}</div>}
            </div>
            {error && (
              <Alert tone="error" title="No se pudo completar la acción">
                {error}
              </Alert>
            )}
            {children}
          </div>
          <div className="flex flex-col-reverse gap-3 rounded-b-2xl border-t border-slate-200 bg-slate-50 px-6 py-4 sm:flex-row sm:justify-end">
            <Button variant="secondary" onClick={onClose} disabled={isPending}>
              Cancelar
            </Button>
            <Button type="submit" variant={submitVariant} isLoading={isPending}>
              {isPending ? pendingLabel : submitLabel}
            </Button>
          </div>
        </form>
      )}
    </dialog>
  )
}

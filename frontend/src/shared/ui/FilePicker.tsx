import { useEffect, useId, useMemo, useRef } from 'react'
import { cn } from '@/shared/lib/cn'
import { formatFileSize } from '@/shared/lib/format-file-size'

interface FilePickerProps {
  label: string
  files: readonly File[]
  accept: string
  maxFiles: number
  hint: string
  error?: string
  required?: boolean
  disabled?: boolean
  onAdd: (files: File[]) => void
  onRemove: (index: number) => void
}

export function FilePicker({ label, files, accept, maxFiles, hint, error, required, disabled, onAdd, onRemove }: FilePickerProps) {
  const inputRef = useRef<HTMLInputElement>(null)
  const inputId = useId()
  const hintId = useId()
  const previews = useMemo(() => files.map((file) => (file.type.startsWith('image/') ? URL.createObjectURL(file) : null)), [files])
  const canAddMore = files.length < maxFiles

  useEffect(() => () => previews.forEach((url) => url && URL.revokeObjectURL(url)), [previews])

  return (
    <div>
      <label htmlFor={inputId} className="mb-1.5 block text-sm font-medium text-slate-700">
        {label}
        {required && (
          <span aria-hidden="true" className="ml-0.5 text-red-500">
            *
          </span>
        )}
      </label>
      <input
        ref={inputRef}
        id={inputId}
        type="file"
        multiple
        accept={accept}
        className="sr-only"
        aria-describedby={hintId}
        aria-invalid={error ? true : undefined}
        disabled={disabled || !canAddMore}
        onChange={(event) => {
          onAdd(Array.from(event.target.files ?? []))
          event.target.value = ''
        }}
      />
      {canAddMore && (
        <button
          type="button"
          disabled={disabled}
          onClick={() => inputRef.current?.click()}
          className={cn(
            'flex w-full flex-col items-center gap-1 rounded-xl border-2 border-dashed px-4 py-5 text-center text-sm transition-colors',
            error ? 'border-red-300 bg-red-50/40' : 'border-slate-300 hover:border-indigo-400 hover:bg-indigo-50/40',
          )}
        >
          <svg viewBox="0 0 20 20" fill="currentColor" aria-hidden="true" className="size-6 text-slate-400">
            <path d="M9.25 13.25a.75.75 0 0 0 1.5 0V4.636l2.955 3.129a.75.75 0 0 0 1.09-1.03l-4.25-4.5a.75.75 0 0 0-1.09 0l-4.25 4.5a.75.75 0 1 0 1.09 1.03L9.25 4.636v8.614Z" />
            <path d="M3.5 12.75a.75.75 0 0 0-1.5 0v2.5A2.75 2.75 0 0 0 4.75 18h10.5A2.75 2.75 0 0 0 18 15.25v-2.5a.75.75 0 0 0-1.5 0v2.5c0 .69-.56 1.25-1.25 1.25H4.75c-.69 0-1.25-.56-1.25-1.25v-2.5Z" />
          </svg>
          <span className="font-medium text-indigo-600">Seleccionar archivos</span>
          <span className="text-xs text-slate-500">
            {files.length} de {maxFiles} adjuntos
          </span>
        </button>
      )}
      {files.length > 0 && (
        <ul className="mt-3 space-y-2">
          {files.map((file, index) => (
            <li key={`${file.name}-${file.lastModified}-${index}`} className="flex items-center gap-3 rounded-lg px-2 py-1.5 ring-1 ring-slate-200">
              {previews[index] ? (
                <img src={previews[index]} alt="" className="size-10 shrink-0 rounded object-cover" />
              ) : (
                <span aria-hidden="true" className="grid size-10 shrink-0 place-items-center rounded bg-red-50 text-xs font-semibold text-red-600">
                  PDF
                </span>
              )}
              <span className="min-w-0 flex-1">
                <span className="block truncate text-sm text-slate-800">{file.name}</span>
                <span className="block text-xs text-slate-500">{formatFileSize(file.size)}</span>
              </span>
              <button
                type="button"
                disabled={disabled}
                onClick={() => onRemove(index)}
                className="rounded-md px-2 py-1 text-xs font-medium text-slate-500 hover:bg-slate-100 hover:text-red-600"
                aria-label={`Quitar ${file.name}`}
              >
                Quitar
              </button>
            </li>
          ))}
        </ul>
      )}
      <p id={hintId} className={cn('mt-1.5 text-xs', error ? 'text-red-600' : 'text-slate-500')}>
        {error ?? hint}
      </p>
    </div>
  )
}

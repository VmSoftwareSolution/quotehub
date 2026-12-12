import { useId, type ComponentProps } from 'react'

type CheckboxFieldProps = Omit<ComponentProps<'input'>, 'type'> & {
  label: string
  description?: string
}

export function CheckboxField({ label, description, id, ...props }: CheckboxFieldProps) {
  const generatedId = useId()
  const inputId = id ?? generatedId

  return (
    <div className="flex gap-3">
      <div className="flex h-6 items-center">
        <input
          id={inputId}
          type="checkbox"
          aria-describedby={description ? `${inputId}-description` : undefined}
          className="size-4 rounded border-slate-300 accent-indigo-600"
          {...props}
        />
      </div>
      <div className="text-sm">
        <label htmlFor={inputId} className="font-medium text-slate-800">
          {label}
        </label>
        {description && (
          <p id={`${inputId}-description`} className="text-slate-500">
            {description}
          </p>
        )}
      </div>
    </div>
  )
}

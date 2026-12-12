import type { ComponentProps } from 'react'

type RadioCardProps = Omit<ComponentProps<'input'>, 'type'> & {
  title: string
  description: string
}

export function RadioCard({ title, description, ...props }: RadioCardProps) {
  return (
    <label className="relative flex cursor-pointer flex-col gap-1 rounded-xl border border-slate-200 bg-white p-4 shadow-xs transition hover:border-slate-300 has-checked:border-indigo-500 has-checked:bg-indigo-50/60 has-checked:ring-2 has-checked:ring-indigo-500/20 has-focus-visible:outline-2 has-focus-visible:outline-offset-2 has-focus-visible:outline-indigo-600">
      <input type="radio" className="peer sr-only" {...props} />
      <span className="text-sm font-semibold text-slate-900">{title}</span>
      <span className="text-xs text-slate-500">{description}</span>
      <span
        aria-hidden="true"
        className="absolute top-4 right-4 size-4 rounded-full border border-slate-300 bg-white peer-checked:border-5 peer-checked:border-indigo-600"
      />
    </label>
  )
}

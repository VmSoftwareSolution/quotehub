import type { ReactNode } from 'react'

interface FormSectionProps {
  title: string
  description: string
  children: ReactNode
}

export function FormSection({ title, description, children }: FormSectionProps) {
  return (
    <section className="grid gap-x-8 gap-y-4 border-b border-slate-200 py-8 first:pt-0 last:border-b-0 last:pb-0 lg:grid-cols-3">
      <div>
        <h2 className="text-base font-semibold text-slate-900">{title}</h2>
        <p className="mt-1 text-sm text-slate-500">{description}</p>
      </div>
      <div className="grid gap-5 sm:grid-cols-6 lg:col-span-2">{children}</div>
    </section>
  )
}

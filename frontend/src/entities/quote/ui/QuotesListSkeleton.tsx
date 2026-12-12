import { Skeleton } from '@/shared/ui/Skeleton'

export function QuotesListSkeleton({ rows }: { rows: number }) {
  return (
    <div role="status" aria-label="Cargando cuentas de cobro" className="divide-y divide-slate-100">
      {Array.from({ length: rows }, (_, index) => (
        <div key={index} className="flex items-center gap-4 px-4 py-3.5">
          <Skeleton className="h-4 w-10" />
          <Skeleton className="h-3.5 flex-1" />
          <Skeleton className="hidden h-6 w-8 rounded-md md:block" />
          <Skeleton className="hidden h-4 w-24 md:block" />
          <Skeleton className="h-4 w-24" />
          <Skeleton className="h-5 w-20 rounded-full" />
        </div>
      ))}
    </div>
  )
}

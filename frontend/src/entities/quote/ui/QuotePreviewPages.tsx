import { describeApiError } from '@/shared/api'
import { cn } from '@/shared/lib/cn'
import { Button } from '@/shared/ui/Button'
import { Skeleton } from '@/shared/ui/Skeleton'
import { Spinner } from '@/shared/ui/Spinner'
import { useQuotePreview } from '../api/quote-queries'

interface QuotePreviewPagesProps {
  tenantId: string
  quoteId: string
  version: number
  className?: string
}

export function QuotePreviewPages({ tenantId, quoteId, version, className }: QuotePreviewPagesProps) {
  const preview = useQuotePreview(tenantId, quoteId, version, true)

  if (preview.isPending) {
    return (
      <div role="status" aria-label="Generando vista previa" className={cn('overflow-hidden rounded-xl bg-slate-100 p-4', className)}>
        <div className="relative mx-auto aspect-[8.5/11] w-full max-w-3xl">
          <Skeleton className="absolute inset-0 rounded-sm" />
          <p className="absolute inset-x-0 top-1/3 flex items-center justify-center gap-2 text-sm text-slate-500">
            <Spinner />
            Generando vista previa…
          </p>
        </div>
      </div>
    )
  }

  if (preview.isError) {
    return (
      <div className="flex flex-col items-center gap-3 py-8 text-center">
        <p className="text-sm text-slate-600">No se pudo generar la vista previa. {describeApiError(preview.error)}</p>
        <Button variant="secondary" onClick={() => void preview.refetch()} isLoading={preview.isFetching}>
          Reintentar
        </Button>
      </div>
    )
  }

  const { content_type: contentType, pages } = preview.data

  return (
    <div className={cn('space-y-4 overflow-y-auto rounded-xl bg-slate-100 p-4', className)} onContextMenu={(event) => event.preventDefault()}>
      {pages.map((page, index) => (
        <img
          key={index}
          src={`data:${contentType};base64,${page}`}
          alt={`Página ${index + 1} de ${pages.length}`}
          draggable={false}
          className="mx-auto w-full max-w-3xl rounded-sm bg-white shadow-md select-none"
        />
      ))}
    </div>
  )
}

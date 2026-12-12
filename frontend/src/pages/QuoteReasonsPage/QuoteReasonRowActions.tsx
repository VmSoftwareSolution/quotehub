import { Link } from 'react-router'
import type { QuoteReason } from '@/entities/quote-reason'
import { DeleteQuoteReasonButton } from '@/features/delete-quote-reason'

const editLinkClassName =
  'inline-flex h-8 items-center rounded-lg px-2.5 text-xs font-medium text-indigo-600 transition-colors hover:bg-indigo-50 hover:text-indigo-700 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-600'

interface QuoteReasonRowActionsProps {
  tenantId: string
  quoteReason: QuoteReason
}

export function QuoteReasonRowActions({ tenantId, quoteReason }: QuoteReasonRowActionsProps) {
  return (
    <>
      <Link
        to={`/workspaces/${tenantId}/quote-reasons/${quoteReason.id}/edit`}
        className={editLinkClassName}
        aria-label={`Editar el motivo ${quoteReason.name}`}
      >
        Editar
      </Link>
      {quoteReason.is_active && <DeleteQuoteReasonButton tenantId={tenantId} quoteReason={quoteReason} appearance="row" />}
    </>
  )
}

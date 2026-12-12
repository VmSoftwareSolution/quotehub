export interface QuoteAction {
  id: string
  label: string
  tone: 'default' | 'danger'
  isPending: boolean
  onSelect: () => void
}

const actionOrder = [
  'status-in_review',
  'approve-quote',
  'download-pdf',
  'status-sent',
  'register-payment',
  'status-pending_payment',
  'status-created',
  'status-cancelled',
]

export function sortQuoteActions(actions: readonly QuoteAction[]): QuoteAction[] {
  const rank = (action: QuoteAction) => {
    const index = actionOrder.indexOf(action.id)
    return index === -1 ? actionOrder.length : index
  }
  return [...actions].sort((left, right) => rank(left) - rank(right))
}

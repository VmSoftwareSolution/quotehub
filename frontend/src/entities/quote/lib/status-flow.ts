import type { QuoteStatus, QuoteStatusChange } from '../model/types'

export const quoteFlowSteps: readonly QuoteStatus[] = ['created', 'in_review', 'approved', 'downloaded', 'sent', 'pending_payment', 'partially_paid', 'paid']

export type QuoteStepState = 'completed' | 'current' | 'skipped' | 'upcoming'

export interface QuoteFlowStep {
  status: QuoteStatus
  state: QuoteStepState
}

function lastActiveStatus(status: QuoteStatus, history: readonly QuoteStatusChange[]): QuoteStatus {
  if (status !== 'cancelled') {
    return status
  }
  const cancellation = [...history].reverse().find((change) => change.to_status === 'cancelled')
  return cancellation?.from_status ?? 'created'
}

export function buildQuoteFlow(status: QuoteStatus, history: readonly QuoteStatusChange[]): QuoteFlowStep[] {
  const reached = lastActiveStatus(status, history)
  const reachedIndex = quoteFlowSteps.indexOf(reached)
  const visited = new Set(history.map((change) => change.to_status))
  visited.add('created')

  return quoteFlowSteps.map((step, index) => {
    if (index === reachedIndex) {
      return { status: step, state: status === 'cancelled' ? 'completed' : 'current' }
    }
    if (index < reachedIndex) {
      return { status: step, state: visited.has(step) ? 'completed' : 'skipped' }
    }
    return { status: step, state: 'upcoming' }
  })
}

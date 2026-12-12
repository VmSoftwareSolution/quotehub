import { cn } from '@/shared/lib/cn'
import { buildQuoteFlow, type QuoteStepState } from '../lib/status-flow'
import { quoteStatusLabels, type QuoteStatus, type QuoteStatusChange } from '../model/types'

interface QuoteStatusStepperProps {
  status: QuoteStatus
  history: readonly QuoteStatusChange[]
  orientation?: 'responsive' | 'vertical'
}

const stateDescriptions: Record<QuoteStepState, string> = {
  completed: 'completado',
  current: 'paso actual',
  skipped: 'omitido',
  upcoming: 'pendiente',
}

export function QuoteStatusStepper({ status, history, orientation = 'responsive' }: QuoteStatusStepperProps) {
  const steps = buildQuoteFlow(status, history)
  const isCancelled = status === 'cancelled'
  const isResponsive = orientation === 'responsive'

  return (
    <div>
      {isCancelled && (
        <p className="mb-4 inline-flex items-center gap-2 rounded-lg bg-red-50 px-3 py-1.5 text-sm font-medium text-red-700 ring-1 ring-inset ring-red-600/20">
          <span aria-hidden="true" className="size-2 rounded-full bg-red-500" />
          Anulada. El flujo se detuvo en el último paso marcado.
        </p>
      )}
      <ol aria-label="Flujo de la cuenta de cobro" className={cn('flex flex-col gap-3', isResponsive && 'md:flex-row md:gap-0')}>
        {steps.map((step, index) => (
          <li
            key={step.status}
            aria-current={step.state === 'current' ? 'step' : undefined}
            className={cn('relative flex items-center gap-3', isResponsive && 'md:flex-1 md:flex-col md:items-center md:gap-2 md:text-center')}
          >
            {index > 0 && isResponsive && (
              <span
                aria-hidden="true"
                className={cn(
                  'absolute hidden md:block md:top-3.5 md:right-1/2 md:h-0.5 md:w-full',
                  step.state === 'upcoming' ? 'bg-slate-200' : isCancelled ? 'bg-slate-300' : 'bg-indigo-500',
                )}
              />
            )}
            <StepMarker state={step.state} position={index + 1} isCancelled={isCancelled} />
            <span
              className={cn(
                'relative text-sm',
                isResponsive && 'md:text-xs',
                step.state === 'current' && 'font-semibold text-indigo-700',
                step.state === 'completed' && 'font-medium text-slate-800',
                step.state === 'skipped' && 'text-slate-400 line-through decoration-slate-300',
                step.state === 'upcoming' && 'text-slate-500',
              )}
            >
              {quoteStatusLabels[step.status]}
              <span className="sr-only">, {stateDescriptions[step.state]}</span>
            </span>
          </li>
        ))}
      </ol>
    </div>
  )
}

function StepMarker({ state, position, isCancelled }: { state: QuoteStepState; position: number; isCancelled: boolean }) {
  return (
    <span
      aria-hidden="true"
      className={cn(
        'relative z-10 grid size-7 shrink-0 place-items-center rounded-full text-xs font-semibold',
        state === 'completed' && (isCancelled ? 'bg-slate-400 text-white' : 'bg-indigo-600 text-white'),
        state === 'current' && 'bg-white text-indigo-700 ring-2 ring-indigo-600 ring-offset-2',
        state === 'skipped' && 'border border-dashed border-slate-300 bg-white text-slate-400',
        state === 'upcoming' && 'border border-slate-300 bg-white text-slate-500',
      )}
    >
      {state === 'completed' ? (
        <svg viewBox="0 0 20 20" fill="currentColor" className="size-4">
          <path fillRule="evenodd" d="M16.7 5.3a1 1 0 0 1 0 1.4l-8 8a1 1 0 0 1-1.4 0l-4-4a1 1 0 1 1 1.4-1.4L8 12.58l7.3-7.3a1 1 0 0 1 1.4 0Z" clipRule="evenodd" />
        </svg>
      ) : (
        position
      )}
    </span>
  )
}

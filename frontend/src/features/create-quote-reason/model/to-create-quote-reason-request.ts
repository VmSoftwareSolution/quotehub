import type { QuoteReasonFormValues } from '@/entities/quote-reason'
import type { CreateQuoteReasonRequest } from '../api/create-quote-reason'

export function toCreateQuoteReasonRequest(values: QuoteReasonFormValues): CreateQuoteReasonRequest {
  return {
    name: values.name,
    abbreviation: values.abbreviation,
    description: values.description,
  }
}

import type { QuoteReasonDetail, QuoteReasonFormValues } from '@/entities/quote-reason'
import type { UpdateQuoteReasonRequest } from '../api/update-quote-reason'

export function toUpdateQuoteReasonRequest(values: QuoteReasonFormValues, quoteReason: QuoteReasonDetail): UpdateQuoteReasonRequest {
  return {
    name: values.name,
    abbreviation: values.abbreviation,
    description: values.description,
    is_active: quoteReason.is_active,
  }
}

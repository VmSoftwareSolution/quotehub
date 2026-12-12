import { toQuoteRequestFields, type QuoteDetail, type QuoteFormValues } from '@/entities/quote'
import type { UpdateQuoteRequest } from '../api/update-quote'

export function toUpdateQuoteRequest(values: QuoteFormValues, quote: QuoteDetail): UpdateQuoteRequest {
  return { ...toQuoteRequestFields(values), version: quote.version }
}

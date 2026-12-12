import { toQuoteRequestFields, type QuoteFormValues } from '@/entities/quote'
import type { CreateQuoteRequest } from '../api/create-quote'

export function toCreateQuoteRequest(values: QuoteFormValues): CreateQuoteRequest {
  return toQuoteRequestFields(values)
}

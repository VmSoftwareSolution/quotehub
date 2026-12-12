import { z } from 'zod'
import type { QuoteReasonDetail } from './types'

export const maxQuoteReasonNameLength = 100
export const maxQuoteReasonDescriptionLength = 500
export const quoteReasonAbbreviationLength = 2

const twoLetters = /^[A-Za-z]{2}$/

export const quoteReasonFormSchema = z.object({
  name: z.string().trim().min(1, 'El nombre es obligatorio.').max(maxQuoteReasonNameLength, `Máximo ${maxQuoteReasonNameLength} caracteres.`),
  abbreviation: z
    .string()
    .trim()
    .min(1, 'La abreviación es obligatoria.')
    .regex(twoLetters, 'Debe tener exactamente 2 letras, sin números, espacios ni símbolos.')
    .transform((value) => value.toUpperCase()),
  description: z
    .string()
    .trim()
    .min(1, 'La descripción es obligatoria.')
    .max(maxQuoteReasonDescriptionLength, `Máximo ${maxQuoteReasonDescriptionLength} caracteres.`),
})

export type QuoteReasonFormInput = z.input<typeof quoteReasonFormSchema>
export type QuoteReasonFormValues = z.output<typeof quoteReasonFormSchema>

export const quoteReasonFormFields = new Set<string>(['name', 'abbreviation', 'description'])

export const emptyQuoteReasonForm: QuoteReasonFormInput = {
  name: '',
  abbreviation: '',
  description: '',
}

export function toQuoteReasonForm(quoteReason: QuoteReasonDetail): QuoteReasonFormInput {
  return {
    name: quoteReason.name,
    abbreviation: quoteReason.abbreviation,
    description: quoteReason.description,
  }
}

export const conflictFieldByCode: Record<string, keyof QuoteReasonFormInput> = {
  'quote_reason.name_already_registered': 'name',
  'quote_reason.abbreviation_already_registered': 'abbreviation',
}

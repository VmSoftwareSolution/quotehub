import type { FieldErrors, UseFormRegister } from 'react-hook-form'
import { TextAreaField } from '@/shared/ui/TextAreaField'
import { TextField } from '@/shared/ui/TextField'
import {
  maxQuoteReasonDescriptionLength,
  maxQuoteReasonNameLength,
  quoteReasonAbbreviationLength,
  type QuoteReasonFormInput,
} from '../model/quote-reason-form-schema'

interface QuoteReasonFormFieldsProps {
  register: UseFormRegister<QuoteReasonFormInput>
  errors: FieldErrors<QuoteReasonFormInput>
}

export function QuoteReasonFormFields({ register, errors }: QuoteReasonFormFieldsProps) {
  return (
    <>
      <TextField
        label="Nombre"
        required
        autoComplete="off"
        placeholder="Ej. Repuestos"
        maxLength={maxQuoteReasonNameLength}
        className="sm:col-span-4"
        error={errors.name?.message}
        {...register('name')}
      />
      <TextField
        label="Abreviación"
        required
        autoComplete="off"
        autoCapitalize="characters"
        spellCheck={false}
        placeholder="Ej. RE"
        maxLength={quoteReasonAbbreviationLength}
        hint="Exactamente 2 letras. Se usará en las cotizaciones."
        className="sm:col-span-2 [&_input]:font-mono [&_input]:uppercase [&_input]:tracking-widest"
        error={errors.abbreviation?.message}
        {...register('abbreviation')}
      />
      <TextAreaField
        label="Descripción"
        required
        rows={4}
        maxLength={maxQuoteReasonDescriptionLength}
        placeholder="Ej. Venta de repuestos y piezas para los equipos del cliente."
        hint={`Explica a qué hace referencia este motivo. Máximo ${maxQuoteReasonDescriptionLength} caracteres.`}
        className="sm:col-span-6"
        error={errors.description?.message}
        {...register('description')}
      />
    </>
  )
}

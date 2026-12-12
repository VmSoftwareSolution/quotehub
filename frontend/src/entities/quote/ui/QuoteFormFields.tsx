import type { ReactNode } from 'react'
import { useWatch, type Control, type FieldErrors, type UseFormRegister } from 'react-hook-form'
import { formatCurrency } from '@/shared/lib/format-currency'
import { SelectField } from '@/shared/ui/SelectField'
import { TextAreaField } from '@/shared/ui/TextAreaField'
import { TextField } from '@/shared/ui/TextField'
import { quoteLimits, type QuoteFormInput } from '../model/quote-form-schema'

export interface QuoteOption {
  id: string
  label: string
}

interface QuoteFormFieldsProps {
  control: Control<QuoteFormInput>
  register: UseFormRegister<QuoteFormInput>
  errors: FieldErrors<QuoteFormInput>
}

interface QuotePartiesFieldsProps extends Omit<QuoteFormFieldsProps, 'control'> {
  clientOptions: readonly QuoteOption[]
  quoteReasonOptions: readonly QuoteOption[]
  clientAction?: ReactNode
  clientHint?: ReactNode
  quoteReasonHint?: ReactNode
}

export function QuotePartiesFields({ register, errors, clientOptions, quoteReasonOptions, clientAction, clientHint, quoteReasonHint }: QuotePartiesFieldsProps) {
  return (
    <>
      <SelectField
        label="Cliente"
        required
        labelAction={clientAction}
        hint={clientHint}
        className="sm:col-span-4"
        error={errors.client_id?.message}
        {...register('client_id')}
      >
        <option value="">Elige un cliente</option>
        {clientOptions.map((option) => (
          <option key={option.id} value={option.id}>
            {option.label}
          </option>
        ))}
      </SelectField>
      <SelectField
        label="Motivo"
        required
        hint={quoteReasonHint}
        className="sm:col-span-2"
        error={errors.quote_reason_id?.message}
        {...register('quote_reason_id')}
      >
        <option value="">Elige un motivo</option>
        {quoteReasonOptions.map((option) => (
          <option key={option.id} value={option.id}>
            {option.label}
          </option>
        ))}
      </SelectField>
      <TextField
        label="Ciudad de emisión"
        required
        autoComplete="off"
        maxLength={quoteLimits.issueCity}
        className="sm:col-span-4"
        error={errors.issue_city?.message}
        {...register('issue_city')}
      />
      <TextField label="Fecha de emisión" required type="date" className="sm:col-span-2" error={errors.issue_date?.message} {...register('issue_date')} />
    </>
  )
}

export function QuoteConceptFields({ control, register, errors }: QuoteFormFieldsProps) {
  const amount = useWatch({ control, name: 'amount' }).trim()
  const parsedAmount = Number(amount)
  const amountPreview = amount !== '' && Number.isFinite(parsedAmount) && parsedAmount > 0 ? formatCurrency(parsedAmount) : null

  return (
    <>
      <TextField
        label="Valor"
        required
        type="number"
        inputMode="decimal"
        min={0}
        step="0.01"
        placeholder="Ej. 1500000"
        hint={amountPreview ? `Se mostrará como ${amountPreview}.` : 'En pesos colombianos, sin puntos de miles.'}
        className="sm:col-span-3 [&_input]:tabular-nums"
        error={errors.amount?.message}
        {...register('amount')}
      />
      <TextField
        label="Contrato / Orden N.º"
        autoComplete="off"
        hint="Opcional."
        maxLength={quoteLimits.contractReference}
        className="sm:col-span-3"
        error={errors.contract_reference?.message}
        {...register('contract_reference')}
      />
      <TextAreaField
        label="Por concepto de"
        required
        rows={4}
        maxLength={quoteLimits.description}
        placeholder="Ej. Mantenimiento preventivo de los equipos de aire acondicionado de la sede principal."
        hint={`Describe el servicio que cobras. Máximo ${quoteLimits.description} caracteres.`}
        className="sm:col-span-6"
        error={errors.description?.message}
        {...register('description')}
      />
      <TextField label="Periodo desde" type="date" hint="Opcional." className="sm:col-span-3" error={errors.period_start?.message} {...register('period_start')} />
      <TextField label="Periodo hasta" type="date" hint="Si indicas periodo, llena ambas fechas." className="sm:col-span-3" error={errors.period_end?.message} {...register('period_end')} />
    </>
  )
}

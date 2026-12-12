import { z } from 'zod'
import { formatCurrency } from '@/shared/lib/format-currency'

export const maxPaymentNoteLength = 500

const amountPattern = /^\d+(\.\d{1,2})?$/
const isoDatePattern = /^\d{4}-\d{2}-\d{2}$/

export function registerPaymentSchema(balance: number, today: string) {
  return z.object({
    amount: z
      .string()
      .trim()
      .min(1, 'El monto es obligatorio.')
      .regex(amountPattern, 'Ingresa un valor numérico con máximo 2 decimales, sin puntos de miles.')
      .refine((value) => Number(value) > 0, 'El monto debe ser mayor que cero.')
      .refine((value) => Number(value) <= balance, `El monto no puede superar el saldo de ${formatCurrency(balance)}.`),
    paid_on: z
      .string()
      .regex(isoDatePattern, 'Ingresa la fecha del pago.')
      .refine((value) => value <= today, 'La fecha del pago no puede ser futura.'),
    note: z.string().trim().max(maxPaymentNoteLength, `Máximo ${maxPaymentNoteLength} caracteres.`),
  })
}

export type RegisterPaymentFormInput = z.input<ReturnType<typeof registerPaymentSchema>>
export type RegisterPaymentFormValues = z.output<ReturnType<typeof registerPaymentSchema>>

export const registerPaymentFormFields = new Set<string>(['amount', 'paid_on', 'note'])

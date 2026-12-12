import { z } from 'zod'
import type { BillingProfile } from '@/entities/billing-profile'

export const billingProfileLimits = {
  documentIssuePlace: 100,
  economicActivities: 100,
  taxRegime: 200,
  address: 200,
  city: 100,
  phone: 30,
  email: 254,
  bankName: 100,
  bankAccountNumber: 30,
  declarations: 4000,
} as const

const minBankAccountDigits = 5
const bankAccountPattern = /^[0-9-]+$/

function requiredText(message: string, max: number) {
  return z.string().trim().min(1, message).max(max, `Máximo ${max} caracteres.`)
}

export const billingProfileFormSchema = z.object({
  document_issue_place: z.string().trim().max(billingProfileLimits.documentIssuePlace, `Máximo ${billingProfileLimits.documentIssuePlace} caracteres.`),
  economic_activities: requiredText('Las actividades económicas son obligatorias.', billingProfileLimits.economicActivities),
  tax_regime: requiredText('La calidad tributaria es obligatoria.', billingProfileLimits.taxRegime),
  address: requiredText('La dirección es obligatoria.', billingProfileLimits.address),
  city: requiredText('La ciudad es obligatoria.', billingProfileLimits.city),
  phone: requiredText('El teléfono es obligatorio.', billingProfileLimits.phone),
  email: z
    .string()
    .trim()
    .min(1, 'El correo es obligatorio.')
    .max(billingProfileLimits.email, `Máximo ${billingProfileLimits.email} caracteres.`)
    .pipe(z.email('Ingresa un correo válido.')),
  bank_name: requiredText('El banco es obligatorio.', billingProfileLimits.bankName),
  bank_account_type: z.enum(['ahorros', 'corriente'], 'Elige el tipo de cuenta.'),
  bank_account_number: z
    .string()
    .trim()
    .min(1, 'El número de cuenta es obligatorio.')
    .regex(bankAccountPattern, 'Solo números y guiones.')
    .refine((value) => {
      const digits = value.replaceAll('-', '').length
      return digits >= minBankAccountDigits && digits <= billingProfileLimits.bankAccountNumber
    }, `Debe tener entre ${minBankAccountDigits} y ${billingProfileLimits.bankAccountNumber} dígitos.`),
  declarations: requiredText('Las declaraciones son obligatorias.', billingProfileLimits.declarations),
})

export type BillingProfileFormInput = z.input<typeof billingProfileFormSchema>
export type BillingProfileFormValues = z.output<typeof billingProfileFormSchema>

export const billingProfileFormFields = new Set<string>(Object.keys(billingProfileFormSchema.shape))

export function toBillingProfileForm(profile: BillingProfile | null): BillingProfileFormInput {
  return {
    document_issue_place: profile?.document_issue_place ?? '',
    economic_activities: profile?.economic_activities ?? '',
    tax_regime: profile?.tax_regime ?? '',
    address: profile?.address ?? '',
    city: profile?.city ?? '',
    phone: profile?.phone ?? '',
    email: profile?.email ?? '',
    bank_name: profile?.bank_name ?? '',
    bank_account_type: profile?.bank_account_type ?? 'ahorros',
    bank_account_number: profile?.bank_account_number ?? '',
    declarations: profile?.declarations ?? '',
  }
}

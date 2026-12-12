import { z } from 'zod'
import { ccLengthMessage, isValidCcLength, nitLength, nitLengthMessage } from '@/shared/lib/identity-document'
import { calculateNitVerificationDigit } from '@/shared/lib/nit-verification-digit'
import type { ClientDetail } from './types'

export const clientLimits = {
  name: 200,
  address: 200,
  city: 100,
  contactName: 150,
  contactEmail: 254,
  contactPhone: 30,
} as const

const digitsOnly = /^[0-9]+$/

function maxLengthMessage(max: number): string {
  return `Máximo ${max} caracteres.`
}

export const clientFormSchema = z
  .object({
    name: z.string().trim().min(1, 'El nombre o razón social es obligatorio.').max(clientLimits.name, maxLengthMessage(clientLimits.name)),
    document_type: z.enum(['cc', 'nit']),
    document_number: z
      .string()
      .trim()
      .min(1, 'El número de documento es obligatorio.')
      .regex(digitsOnly, 'Solo números, sin puntos, espacios ni guiones.'),
    verification_digit: z.string().trim(),
    address: z.string().trim().min(1, 'La dirección es obligatoria.').max(clientLimits.address, maxLengthMessage(clientLimits.address)),
    city: z.string().trim().min(1, 'La ciudad es obligatoria.').max(clientLimits.city, maxLengthMessage(clientLimits.city)),
    contact_name: z.string().trim().max(clientLimits.contactName, maxLengthMessage(clientLimits.contactName)),
    contact_email: z
      .string()
      .trim()
      .max(clientLimits.contactEmail, maxLengthMessage(clientLimits.contactEmail))
      .refine((value) => value === '' || z.email().safeParse(value).success, 'Ingresa un correo válido.'),
    contact_phone: z.string().trim().max(clientLimits.contactPhone, maxLengthMessage(clientLimits.contactPhone)),
  })
  .superRefine(
    (values, ctx) => {
      const documentNumber = values.document_number.trim()
      const isDigits = digitsOnly.test(documentNumber)
      if (values.document_type === 'cc') {
        if (isDigits && !isValidCcLength(documentNumber)) {
          ctx.addIssue({ code: 'custom', path: ['document_number'], message: ccLengthMessage })
        }
        return
      }
      if (isDigits && documentNumber.length !== nitLength) {
        ctx.addIssue({ code: 'custom', path: ['document_number'], message: nitLengthMessage })
      }
      const digit = values.verification_digit.trim()
      if (digit === '') {
        ctx.addIssue({ code: 'custom', path: ['verification_digit'], message: 'El dígito de verificación es obligatorio para un NIT.' })
      } else if (!/^[0-9]$/.test(digit)) {
        ctx.addIssue({ code: 'custom', path: ['verification_digit'], message: 'Debe ser un solo dígito (0 a 9).' })
      } else if (isDigits && documentNumber.length === nitLength && calculateNitVerificationDigit(documentNumber) !== Number(digit)) {
        ctx.addIssue({ code: 'custom', path: ['verification_digit'], message: 'El dígito de verificación no corresponde al NIT.' })
      }
    },
    { when: (payload) => typeof payload.value === 'object' && payload.value !== null },
  )

export type ClientFormInput = z.input<typeof clientFormSchema>
export type ClientFormValues = z.output<typeof clientFormSchema>

export const clientFormFields = new Set<string>([
  'name',
  'document_type',
  'document_number',
  'verification_digit',
  'address',
  'city',
  'contact_name',
  'contact_email',
  'contact_phone',
])

export const emptyClientForm: ClientFormInput = {
  name: '',
  document_type: 'nit',
  document_number: '',
  verification_digit: '',
  address: '',
  city: '',
  contact_name: '',
  contact_email: '',
  contact_phone: '',
}

export function toClientForm(client: ClientDetail): ClientFormInput {
  return {
    name: client.name,
    document_type: client.document_type,
    document_number: client.document_number,
    verification_digit: client.verification_digit === null ? '' : String(client.verification_digit),
    address: client.address,
    city: client.city,
    contact_name: client.contact_name ?? '',
    contact_email: client.contact_email ?? '',
    contact_phone: client.contact_phone ?? '',
  }
}

export const clientConflictFieldByCode: Record<string, keyof ClientFormInput> = {
  'client.document_already_registered': 'document_number',
}

export interface ClientRequestFields {
  name: string
  document_type: ClientFormValues['document_type']
  document_number: string
  verification_digit: number | null
  address: string
  city: string
  contact_name: string | null
  contact_email: string | null
  contact_phone: string | null
}

function nullIfBlank(value: string): string | null {
  return value === '' ? null : value
}

export function toClientRequestFields(values: ClientFormValues): ClientRequestFields {
  const isNit = values.document_type === 'nit'
  return {
    name: values.name,
    document_type: values.document_type,
    document_number: values.document_number,
    verification_digit: isNit && values.verification_digit !== '' ? Number(values.verification_digit) : null,
    address: values.address,
    city: values.city,
    contact_name: nullIfBlank(values.contact_name),
    contact_email: values.contact_email === '' ? null : values.contact_email.toLowerCase(),
    contact_phone: nullIfBlank(values.contact_phone),
  }
}

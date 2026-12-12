import { z } from 'zod'
import { calculateNitVerificationDigit, isNitCandidate } from '@/entities/tenant'

const digitsOnly = /^[0-9]+$/
const digitsMessage = 'Solo números, sin puntos, espacios ni guiones.'

export const maxRuts = 10

export const createTenantSchema = z
  .object({
    person_type: z.enum(['natural', 'juridica']),
    display_name: z.string().trim().min(1, 'El nombre visible es obligatorio.').max(150, 'Máximo 150 caracteres.'),
    legal_name: z.string().trim().max(200, 'Máximo 200 caracteres.'),
    document_number: z
      .string()
      .trim()
      .min(1, 'El número de identificación es obligatorio.')
      .max(15, 'Máximo 15 dígitos.')
      .regex(digitsOnly, digitsMessage),
    verification_digit: z.string().trim(),
    ruts: z
      .array(z.object({ value: z.string().trim().max(20, 'Máximo 20 caracteres.') }))
      .max(maxRuts, `Se pueden registrar máximo ${maxRuts} RUT.`),
    require_approval_for_pdf: z.boolean(),
    admin: z.object({
      document_number: z
        .string()
        .trim()
        .max(15, 'Máximo 15 dígitos.')
        .refine((value) => value === '' || digitsOnly.test(value), digitsMessage),
      full_name: z.string().trim().max(150, 'Máximo 150 caracteres.'),
      email: z
        .string()
        .trim()
        .min(1, 'El correo es obligatorio.')
        .max(254, 'Máximo 254 caracteres.')
        .pipe(z.email('Ingresa un correo válido.')),
      temporary_password: z.string().min(8, 'Mínimo 8 caracteres.').max(128, 'Máximo 128 caracteres.'),
    }),
  })
  .superRefine((values, ctx) => {
    const seen = new Set<string>()
    values.ruts.forEach(({ value }, index) => {
      const rut = value.trim().toLowerCase()
      if (rut === '') {
        return
      }
      if (seen.has(rut)) {
        ctx.addIssue({ code: 'custom', path: ['ruts', index, 'value'], message: 'No se puede registrar el mismo RUT más de una vez.' })
      }
      seen.add(rut)
    })

    if (values.person_type !== 'juridica') {
      return
    }
    if (values.legal_name.trim() === '') {
      ctx.addIssue({ code: 'custom', path: ['legal_name'], message: 'La razón social es obligatoria para una persona jurídica.' })
    }

    const digit = values.verification_digit.trim()
    if (digit === '') {
      ctx.addIssue({ code: 'custom', path: ['verification_digit'], message: 'El dígito de verificación es obligatorio para un NIT.' })
    } else if (!/^[0-9]$/.test(digit)) {
      ctx.addIssue({ code: 'custom', path: ['verification_digit'], message: 'Debe ser un solo dígito (0 a 9).' })
    } else if (isNitCandidate(values.document_number.trim()) && calculateNitVerificationDigit(values.document_number.trim()) !== Number(digit)) {
      ctx.addIssue({ code: 'custom', path: ['verification_digit'], message: 'El dígito de verificación no corresponde al NIT.' })
    }

    if (values.admin.document_number.trim() === '') {
      ctx.addIssue({
        code: 'custom',
        path: ['admin', 'document_number'],
        message: 'La cédula del administrador inicial es obligatoria para una persona jurídica.',
      })
    }
    if (values.admin.full_name.trim() === '') {
      ctx.addIssue({
        code: 'custom',
        path: ['admin', 'full_name'],
        message: 'El nombre del administrador inicial es obligatorio para una persona jurídica.',
      })
    }
  }, { when: (payload) => typeof payload.value === 'object' && payload.value !== null })

export type CreateTenantFormInput = z.input<typeof createTenantSchema>
export type CreateTenantFormValues = z.output<typeof createTenantSchema>

export const emptyCreateTenantForm: CreateTenantFormInput = {
  person_type: 'juridica',
  display_name: '',
  legal_name: '',
  document_number: '',
  verification_digit: '',
  ruts: [{ value: '' }],
  require_approval_for_pdf: false,
  admin: { document_number: '', full_name: '', email: '', temporary_password: '' },
}

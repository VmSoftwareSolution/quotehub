import { z } from 'zod'
import { userDocumentNumberSchema, userFullNameSchema, userRoleSchema } from '@/entities/user'

export const createUserSchema = z
  .object({
    full_name: userFullNameSchema,
    document_number: userDocumentNumberSchema,
    email: z.string().trim().min(1, 'El correo es obligatorio.').max(254, 'Máximo 254 caracteres.').pipe(z.email('Ingresa un correo válido.')),
    role: userRoleSchema,
    temporary_password: z.string().min(8, 'Mínimo 8 caracteres.').max(128, 'Máximo 128 caracteres.'),
  })
  .refine((values) => values.temporary_password.trim().toLowerCase() !== values.email.trim().toLowerCase(), {
    path: ['temporary_password'],
    message: 'La contraseña temporal no puede ser igual al correo.',
  })

export type CreateUserFormInput = z.input<typeof createUserSchema>
export type CreateUserFormValues = z.output<typeof createUserSchema>

export const emptyCreateUserForm: CreateUserFormInput = {
  full_name: '',
  document_number: '',
  email: '',
  role: 'vendedor',
  temporary_password: '',
}

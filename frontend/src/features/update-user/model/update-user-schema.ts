import { z } from 'zod'
import { userDocumentNumberSchema, userFullNameSchema, userRoleSchema, type TenantUserDetail } from '@/entities/user'

export const updateUserSchema = z.object({
  full_name: userFullNameSchema,
  document_number: userDocumentNumberSchema,
  role: userRoleSchema,
})

export type UpdateUserFormInput = z.input<typeof updateUserSchema>
export type UpdateUserFormValues = z.output<typeof updateUserSchema>

export function toUpdateUserForm(user: TenantUserDetail): UpdateUserFormInput {
  return {
    full_name: user.full_name,
    document_number: user.document_number,
    role: user.role,
  }
}

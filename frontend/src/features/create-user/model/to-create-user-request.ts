import type { CreateUserRequest } from '../api/create-user'
import type { CreateUserFormValues } from './create-user-schema'

export function toCreateUserRequest(values: CreateUserFormValues): CreateUserRequest {
  return {
    document_number: values.document_number,
    full_name: values.full_name,
    email: values.email.toLowerCase(),
    role: values.role,
    temporary_password: values.temporary_password,
  }
}

import type { TenantUserDetail } from '@/entities/user'
import type { UpdateUserRequest } from '../api/update-user'
import type { UpdateUserFormValues } from './update-user-schema'

export function toUpdateUserRequest(values: UpdateUserFormValues, user: TenantUserDetail, isSelf: boolean): UpdateUserRequest {
  return {
    document_number: values.document_number,
    full_name: values.full_name,
    role: isSelf ? user.role : values.role,
    is_active: user.is_active,
  }
}

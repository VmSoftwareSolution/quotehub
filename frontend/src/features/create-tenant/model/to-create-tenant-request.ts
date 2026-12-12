import { documentTypeByPersonType } from '@/entities/tenant'
import type { CreateTenantRequest } from '../api/create-tenant'
import type { CreateTenantFormValues } from './create-tenant-schema'

function nullIfBlank(value: string): string | null {
  const trimmed = value.trim()
  return trimmed === '' ? null : trimmed
}

export function toCreateTenantRequest(values: CreateTenantFormValues): CreateTenantRequest {
  const isJuridica = values.person_type === 'juridica'

  return {
    person_type: values.person_type,
    display_name: values.display_name,
    legal_name: isJuridica ? nullIfBlank(values.legal_name) : null,
    document_type: documentTypeByPersonType[values.person_type],
    document_number: values.document_number,
    verification_digit: isJuridica && values.verification_digit !== '' ? Number(values.verification_digit) : null,
    ruts: values.ruts.map(({ value }) => value.trim()).filter((rut) => rut !== ''),
    require_approval_for_pdf: values.require_approval_for_pdf,
    admin: {
      document_number: nullIfBlank(values.admin.document_number),
      full_name: nullIfBlank(values.admin.full_name),
      email: values.admin.email.toLowerCase(),
      temporary_password: values.admin.temporary_password,
    },
  }
}

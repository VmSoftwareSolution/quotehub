import { toRutList, type TenantDetail } from '@/entities/tenant'
import type { UpdateTenantRequest } from '../api/update-tenant'
import type { UpdateTenantFormValues } from './update-tenant-schema'

export function toUpdateTenantRequest(values: UpdateTenantFormValues, tenant: TenantDetail): UpdateTenantRequest {
  const legalName = values.legal_name.trim()

  return {
    display_name: values.display_name,
    legal_name: tenant.person_type === 'juridica' && legalName !== '' ? legalName : null,
    ruts: toRutList(values.ruts),
    require_approval_for_pdf: values.require_approval_for_pdf,
    is_active: tenant.is_active,
  }
}

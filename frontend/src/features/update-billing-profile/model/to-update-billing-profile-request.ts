import type { UpdateBillingProfileRequest } from '../api/update-billing-profile'
import type { BillingProfileFormValues } from './billing-profile-form-schema'

export function toUpdateBillingProfileRequest(values: BillingProfileFormValues): UpdateBillingProfileRequest {
  return {
    document_issue_place: values.document_issue_place === '' ? null : values.document_issue_place,
    economic_activities: values.economic_activities,
    tax_regime: values.tax_regime,
    address: values.address,
    city: values.city,
    phone: values.phone,
    email: values.email.toLowerCase(),
    bank_name: values.bank_name,
    bank_account_type: values.bank_account_type,
    bank_account_number: values.bank_account_number,
    declarations: values.declarations,
  }
}

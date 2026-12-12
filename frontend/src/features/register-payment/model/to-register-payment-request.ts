import type { RegisterPaymentFormValues } from './register-payment-schema'

export function toRegisterPaymentFormData(values: RegisterPaymentFormValues, attachments: readonly File[], version: number): FormData {
  const formData = new FormData()
  formData.append('amount', values.amount)
  formData.append('paid_on', values.paid_on)
  if (values.note !== '') {
    formData.append('note', values.note)
  }
  formData.append('version', String(version))
  attachments.forEach((file) => formData.append('attachments', file, file.name))
  return formData
}

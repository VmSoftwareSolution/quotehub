import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm, type FieldPath } from 'react-hook-form'
import {
  bankAccountTypeLabels,
  bankAccountTypes,
  BillingIssuerCard,
  suggestedDeclarations,
  type BillingProfileView,
} from '@/entities/billing-profile'
import { ApiError, describeApiError } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { Alert } from '@/shared/ui/Alert'
import { Button } from '@/shared/ui/Button'
import { FormSection } from '@/shared/ui/FormSection'
import { RadioCard } from '@/shared/ui/RadioCard'
import { TextAreaField } from '@/shared/ui/TextAreaField'
import { TextField } from '@/shared/ui/TextField'
import { useUnsavedChangesGuard } from '@/shared/ui/useUnsavedChangesGuard'
import { useUpdateBillingProfile } from '../api/update-billing-profile'
import {
  billingProfileFormFields,
  billingProfileFormSchema,
  billingProfileLimits,
  toBillingProfileForm,
  type BillingProfileFormInput,
  type BillingProfileFormValues,
} from '../model/billing-profile-form-schema'
import { toUpdateBillingProfileRequest } from '../model/to-update-billing-profile-request'

type FormField = FieldPath<BillingProfileFormInput>

function toFormField(key: string): FormField | undefined {
  return billingProfileFormFields.has(key) ? (key as FormField) : undefined
}

const bankAccountTypeDescriptions: Record<(typeof bankAccountTypes)[number], string> = {
  ahorros: 'Cuenta de ahorros a nombre del beneficiario.',
  corriente: 'Cuenta corriente a nombre del beneficiario.',
}

interface UpdateBillingProfileFormProps {
  tenantId: string
  billingProfile: BillingProfileView
}

export function UpdateBillingProfileForm({ tenantId, billingProfile }: UpdateBillingProfileFormProps) {
  const updateBillingProfile = useUpdateBillingProfile(tenantId)
  const [unmappedErrors, setUnmappedErrors] = useState<string[]>([])
  const {
    register,
    handleSubmit,
    setError,
    setValue,
    reset,
    formState: { errors, isDirty },
  } = useForm<BillingProfileFormInput, unknown, BillingProfileFormValues>({
    resolver: zodResolver(billingProfileFormSchema),
    defaultValues: toBillingProfileForm(billingProfile.profile),
    mode: 'onTouched',
  })
  const unsavedChangesDialog = useUnsavedChangesGuard(isDirty)
  const isFirstSetup = billingProfile.profile === null

  function applyServerErrors(error: unknown) {
    if (!(error instanceof ApiError)) {
      return
    }
    const unmapped: string[] = []
    Object.entries(error.fieldErrors).forEach(([key, messages], index) => {
      const field = toFormField(key)
      if (field) {
        setError(field, { type: 'server', message: messages[0] }, { shouldFocus: index === 0 })
      } else {
        unmapped.push(...messages)
      }
    })
    setUnmappedErrors(unmapped)
  }

  const onSubmit = handleSubmit(async (values) => {
    setUnmappedErrors([])
    try {
      const response = await updateBillingProfile.mutateAsync(toUpdateBillingProfileRequest(values))
      reset(values)
      toast.success(response.message, isFirstSetup ? 'Ya puedes crear cuentas de cobro.' : undefined)
    } catch (error) {
      applyServerErrors(error)
    }
  })

  function applySuggestedDeclarations() {
    setValue('declarations', suggestedDeclarations, { shouldDirty: true, shouldValidate: true })
  }

  return (
    <form onSubmit={onSubmit} noValidate className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:p-8">
      {isFirstSetup && (
        <Alert tone="info" title="Configura el perfil para empezar a cobrar" className="mb-8">
          Estos datos aparecen en cada cuenta de cobro del espacio de trabajo. Mientras no lo guardes, no se podrán crear cuentas de cobro.
        </Alert>
      )}

      {updateBillingProfile.isError && (
        <Alert tone="error" title="No se pudo guardar el perfil de cobro" className="mb-8">
          <p>{describeApiError(updateBillingProfile.error)}</p>
          {unmappedErrors.length > 0 && (
            <ul className="mt-2 list-disc pl-5">
              {unmappedErrors.map((message) => (
                <li key={message}>{message}</li>
              ))}
            </ul>
          )}
        </Alert>
      )}

      <FormSection title="Datos del beneficiario" description="Quién cobra. El nombre y el documento salen del espacio de trabajo; el resto lo defines aquí.">
        <BillingIssuerCard issuer={billingProfile.issuer} />
        <TextField
          label="Lugar de expedición del documento"
          placeholder="Ej. Cali, Valle del Cauca"
          hint="Opcional."
          maxLength={billingProfileLimits.documentIssuePlace}
          className="sm:col-span-3"
          error={errors.document_issue_place?.message}
          {...register('document_issue_place')}
        />
        <TextField
          label="Actividades económicas (RUT)"
          required
          placeholder="Ej. 4321 / 4330 / 9511"
          hint="Códigos CIIU tal como aparecen en el RUT."
          maxLength={billingProfileLimits.economicActivities}
          className="sm:col-span-3"
          error={errors.economic_activities?.message}
          {...register('economic_activities')}
        />
        <TextField
          label="Calidad tributaria"
          required
          placeholder="Ej. Persona Natural — No Responsable de IVA (Cód. 49) — Declarante de Renta"
          maxLength={billingProfileLimits.taxRegime}
          className="sm:col-span-6"
          error={errors.tax_regime?.message}
          {...register('tax_regime')}
        />
        <TextField
          label="Dirección"
          required
          autoComplete="street-address"
          maxLength={billingProfileLimits.address}
          className="sm:col-span-4"
          error={errors.address?.message}
          {...register('address')}
        />
        <TextField
          label="Ciudad"
          required
          autoComplete="address-level2"
          hint="Se usa como ciudad de emisión por defecto."
          maxLength={billingProfileLimits.city}
          className="sm:col-span-2"
          error={errors.city?.message}
          {...register('city')}
        />
        <TextField
          label="Teléfono"
          required
          type="tel"
          autoComplete="tel"
          maxLength={billingProfileLimits.phone}
          className="sm:col-span-2"
          error={errors.phone?.message}
          {...register('phone')}
        />
        <TextField
          label="Correo electrónico"
          required
          type="email"
          autoComplete="email"
          maxLength={billingProfileLimits.email}
          className="sm:col-span-4"
          error={errors.email?.message}
          {...register('email')}
        />
      </FormSection>

      <FormSection title="Datos bancarios" description="Cuenta donde el cliente debe consignar el pago.">
        <TextField
          label="Banco"
          required
          placeholder="Ej. Bancolombia"
          maxLength={billingProfileLimits.bankName}
          className="sm:col-span-6"
          error={errors.bank_name?.message}
          {...register('bank_name')}
        />
        <fieldset className="sm:col-span-6" aria-describedby={errors.bank_account_type ? 'bank-account-type-error' : undefined}>
          <legend className="mb-1.5 block text-sm font-medium text-slate-700">
            Tipo de cuenta<span className="ml-0.5 text-red-500" aria-hidden="true">*</span>
          </legend>
          <div className="grid gap-3 sm:grid-cols-2">
            {bankAccountTypes.map((type) => (
              <RadioCard
                key={type}
                {...register('bank_account_type')}
                value={type}
                title={bankAccountTypeLabels[type]}
                description={bankAccountTypeDescriptions[type]}
              />
            ))}
          </div>
          {errors.bank_account_type && (
            <p id="bank-account-type-error" className="mt-1.5 text-xs text-red-600">
              {errors.bank_account_type.message}
            </p>
          )}
        </fieldset>
        <TextField
          label="Número de cuenta"
          required
          inputMode="numeric"
          autoComplete="off"
          hint="Entre 5 y 30 dígitos. Puedes usar guiones."
          maxLength={40}
          className="sm:col-span-4 [&_input]:font-mono"
          error={errors.bank_account_number?.message}
          {...register('bank_account_number')}
        />
      </FormSection>

      <FormSection
        title="Declaraciones legales"
        description="Texto que se imprime al final de cada cuenta de cobro. Separa los párrafos con una línea en blanco."
      >
        <TextAreaField
          label="Declaraciones"
          required
          rows={10}
          maxLength={billingProfileLimits.declarations}
          hint={
            <span className="flex flex-wrap items-center justify-between gap-2">
              <span>Máximo {billingProfileLimits.declarations} caracteres.</span>
              <button type="button" className="font-medium text-indigo-600 hover:text-indigo-500" onClick={applySuggestedDeclarations}>
                Usar texto sugerido
              </button>
            </span>
          }
          className="sm:col-span-6"
          error={errors.declarations?.message}
          {...register('declarations')}
        />
      </FormSection>

      {unsavedChangesDialog}

      <div className="mt-8 flex flex-col-reverse gap-3 border-t border-slate-200 pt-6 sm:flex-row sm:justify-end">
        <Button type="submit" isLoading={updateBillingProfile.isPending} disabled={!isDirty && !isFirstSetup}>
          {updateBillingProfile.isPending ? 'Guardando…' : 'Guardar perfil de cobro'}
        </Button>
      </div>
    </form>
  )
}

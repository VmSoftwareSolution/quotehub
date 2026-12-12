import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm, useWatch, type FieldPath } from 'react-hook-form'
import {
  calculateNitVerificationDigit,
  isNitCandidate,
  maxCcLength,
  nitLength,
  RutsField,
  toRutFieldPath,
} from '@/entities/tenant'
import { ApiError, describeApiError } from '@/shared/api'
import { generatePassword } from '@/shared/lib/generate-password'
import { Alert } from '@/shared/ui/Alert'
import { Button } from '@/shared/ui/Button'
import { CheckboxField } from '@/shared/ui/CheckboxField'
import { FormSection } from '@/shared/ui/FormSection'
import { RadioCard } from '@/shared/ui/RadioCard'
import { TextField } from '@/shared/ui/TextField'
import { useUnsavedChangesGuard } from '@/shared/ui/useUnsavedChangesGuard'
import { useCreateTenant } from '../api/create-tenant'
import {
  createTenantSchema,
  emptyCreateTenantForm,
  type CreateTenantFormInput,
  type CreateTenantFormValues,
} from '../model/create-tenant-schema'
import { toCreateTenantRequest } from '../model/to-create-tenant-request'
import { CreateTenantSuccess } from './CreateTenantSuccess'

type FormField = FieldPath<CreateTenantFormInput>

const formFields = new Set<string>([
  'person_type',
  'display_name',
  'legal_name',
  'document_number',
  'verification_digit',
  'ruts',
  'require_approval_for_pdf',
  'admin.document_number',
  'admin.full_name',
  'admin.email',
  'admin.temporary_password',
])

function toFormField(key: string): FormField | undefined {
  return toRutFieldPath(key) ?? (formFields.has(key) ? (key as FormField) : undefined)
}

const conflictFieldByCode: Record<string, FormField> = {
  'tenant.document_already_registered': 'document_number',
  'user.email_already_registered': 'admin.email',
}

const juridicaOnlyFields: FormField[] = ['legal_name', 'verification_digit', 'admin.document_number', 'admin.full_name']

export function CreateTenantForm() {
  const createTenant = useCreateTenant()
  const [unmappedErrors, setUnmappedErrors] = useState<string[]>([])
  const [isPasswordVisible, setIsPasswordVisible] = useState(false)
  const {
    register,
    handleSubmit,
    control,
    setError,
    setValue,
    clearErrors,
    reset,
    formState: { errors, isDirty },
  } = useForm<CreateTenantFormInput, unknown, CreateTenantFormValues>({
    resolver: zodResolver(createTenantSchema),
    defaultValues: emptyCreateTenantForm,
    mode: 'onTouched',
  })
  const unsavedChangesDialog = useUnsavedChangesGuard(isDirty && !createTenant.isSuccess)

  const isJuridica = useWatch({ control, name: 'person_type' }) === 'juridica'
  const documentNumber = useWatch({ control, name: 'document_number' }).trim()
  const suggestedDigit = isJuridica && isNitCandidate(documentNumber) && documentNumber.length === nitLength ? calculateNitVerificationDigit(documentNumber) : null

  function applyServerErrors(error: unknown) {
    if (!(error instanceof ApiError)) {
      return
    }
    const conflictField = error.problem.code ? conflictFieldByCode[error.problem.code] : undefined
    if (conflictField) {
      setError(conflictField, { type: 'server', message: error.problem.title }, { shouldFocus: true })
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
      await createTenant.mutateAsync(toCreateTenantRequest(values))
    } catch (error) {
      applyServerErrors(error)
    }
  })

  function resetForm() {
    createTenant.reset()
    reset(emptyCreateTenantForm)
    setIsPasswordVisible(false)
  }

  function handleGeneratePassword() {
    setValue('admin.temporary_password', generatePassword(), { shouldValidate: true, shouldDirty: true })
    setIsPasswordVisible(true)
  }

  if (createTenant.isSuccess && createTenant.variables) {
    return (
      <CreateTenantSuccess
        message={createTenant.data.message}
        result={createTenant.data.results}
        displayName={createTenant.variables.display_name}
        adminEmail={createTenant.variables.admin.email}
        onCreateAnother={resetForm}
      />
    )
  }

  const personTypeField = register('person_type', { onChange: () => clearErrors(juridicaOnlyFields) })

  return (
    <form onSubmit={onSubmit} noValidate className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:p-8">
      {createTenant.isError && (
        <Alert tone="error" title="No se pudo crear el espacio de trabajo" className="mb-8">
          <p>{describeApiError(createTenant.error)}</p>
          {unmappedErrors.length > 0 && (
            <ul className="mt-2 list-disc pl-5">
              {unmappedErrors.map((message) => (
                <li key={message}>{message}</li>
              ))}
            </ul>
          )}
        </Alert>
      )}

      <FormSection title="Tipo de persona" description="Define cómo se identifica el cliente ante la DIAN.">
        <fieldset className="grid gap-3 sm:col-span-6 sm:grid-cols-2">
          <legend className="sr-only">Tipo de persona</legend>
          <RadioCard {...personTypeField} value="juridica" title="Persona jurídica" description="Empresa identificada con NIT y razón social." />
          <RadioCard {...personTypeField} value="natural" title="Persona natural" description="Persona identificada con cédula de ciudadanía." />
        </fieldset>
      </FormSection>

      <FormSection title="Datos del espacio de trabajo" description="Información del cliente que usará QuoteHub.">
        <TextField
          label="Nombre visible"
          required
          hint="Así se mostrará en la aplicación y en las cotizaciones."
          className="sm:col-span-6"
          autoComplete="organization"
          error={errors.display_name?.message}
          {...register('display_name')}
        />
        {isJuridica && (
          <TextField
            label="Razón social"
            required
            className="sm:col-span-6"
            error={errors.legal_name?.message}
            {...register('legal_name')}
          />
        )}
        <TextField
          label={isJuridica ? 'NIT' : 'Número de cédula'}
          required
          inputMode="numeric"
          maxLength={isJuridica ? nitLength : maxCcLength}
          hint={isJuridica ? `${nitLength} dígitos, sin dígito de verificación.` : 'Entre 6 y 10 dígitos, sin puntos ni espacios.'}
          className={isJuridica ? 'sm:col-span-4' : 'sm:col-span-6'}
          error={errors.document_number?.message}
          {...register('document_number')}
        />
        {isJuridica && (
          <TextField
            label="Dígito de verificación"
            required
            inputMode="numeric"
            maxLength={1}
            className="sm:col-span-2"
            error={errors.verification_digit?.message}
            hint={
              suggestedDigit !== null && (
                <button
                  type="button"
                  className="font-medium text-indigo-600 hover:text-indigo-500"
                  onClick={() => setValue('verification_digit', String(suggestedDigit), { shouldValidate: true })}
                >
                  Usar calculado: {suggestedDigit}
                </button>
              )
            }
            {...register('verification_digit')}
          />
        )}
        <RutsField
          control={control}
          register={register}
          listError={errors.ruts?.message}
          itemError={(index) => errors.ruts?.[index]?.value?.message}
        />
        <div className="sm:col-span-6">
          <CheckboxField
            label="Exigir aprobación para descargar el PDF"
            description="Las cotizaciones deberán ser aprobadas antes de generar su PDF."
            {...register('require_approval_for_pdf')}
          />
        </div>
      </FormSection>

      <FormSection
        title="Administrador inicial"
        description="Tendrá el rol de administrador del espacio y deberá cambiar la contraseña en su primer ingreso."
      >
        <TextField
          label="Correo electrónico"
          required
          type="email"
          autoComplete="off"
          className="sm:col-span-6"
          error={errors.admin?.email?.message}
          {...register('admin.email')}
        />
        <TextField
          label="Nombre completo"
          required={isJuridica}
          hint={isJuridica ? undefined : 'Opcional.'}
          className="sm:col-span-3"
          error={errors.admin?.full_name?.message}
          {...register('admin.full_name')}
        />
        <TextField
          label="Cédula"
          required={isJuridica}
          inputMode="numeric"
          maxLength={maxCcLength}
          hint={isJuridica ? 'Entre 6 y 10 dígitos.' : 'Opcional. Entre 6 y 10 dígitos.'}
          className="sm:col-span-3"
          error={errors.admin?.document_number?.message}
          {...register('admin.document_number')}
        />
        <TextField
          label="Contraseña temporal"
          required
          type={isPasswordVisible ? 'text' : 'password'}
          autoComplete="new-password"
          hint="Mínimo 8 caracteres."
          className="sm:col-span-6"
          error={errors.admin?.temporary_password?.message}
          trailing={
            <>
              <Button variant="ghost" size="sm" onClick={() => setIsPasswordVisible((visible) => !visible)}>
                {isPasswordVisible ? 'Ocultar' : 'Ver'}
              </Button>
              <Button variant="ghost" size="sm" onClick={handleGeneratePassword}>
                Generar
              </Button>
            </>
          }
          {...register('admin.temporary_password')}
        />
      </FormSection>

      {unsavedChangesDialog}

      <div className="mt-8 flex flex-col-reverse gap-3 border-t border-slate-200 pt-6 sm:flex-row sm:justify-end">
        <Button variant="secondary" onClick={resetForm} disabled={createTenant.isPending}>
          Limpiar
        </Button>
        <Button type="submit" isLoading={createTenant.isPending}>
          {createTenant.isPending ? 'Creando…' : 'Crear espacio de trabajo'}
        </Button>
      </div>
    </form>
  )
}

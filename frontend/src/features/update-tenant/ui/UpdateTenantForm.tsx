import { zodResolver } from '@hookform/resolvers/zod'
import { useMemo, useState } from 'react'
import { useForm, type FieldPath } from 'react-hook-form'
import { Link } from 'react-router'
import { personTypeLabels, RutsField, TenantDocument, toRutFieldPath, type TenantDetail } from '@/entities/tenant'
import { ApiError, describeApiError } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { Alert } from '@/shared/ui/Alert'
import { Button } from '@/shared/ui/Button'
import { CheckboxField } from '@/shared/ui/CheckboxField'
import { FormSection } from '@/shared/ui/FormSection'
import { TextField } from '@/shared/ui/TextField'
import { useUnsavedChangesGuard } from '@/shared/ui/useUnsavedChangesGuard'
import { useUpdateTenant } from '../api/update-tenant'
import { toUpdateTenantRequest } from '../model/to-update-tenant-request'
import {
  createUpdateTenantSchema,
  toUpdateTenantForm,
  type UpdateTenantFormInput,
  type UpdateTenantFormValues,
} from '../model/update-tenant-schema'

type FormField = FieldPath<UpdateTenantFormInput>

const formFields = new Set<string>(['display_name', 'legal_name', 'ruts', 'require_approval_for_pdf'])

function toFormField(key: string): FormField | undefined {
  return toRutFieldPath(key) ?? (formFields.has(key) ? (key as FormField) : undefined)
}

const secondaryLinkClassName =
  'inline-flex h-10 items-center justify-center rounded-lg bg-white px-4 text-sm font-medium text-slate-700 shadow-sm ring-1 ring-inset ring-slate-300 transition-colors hover:bg-slate-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-slate-400'

export function UpdateTenantForm({ tenant }: { tenant: TenantDetail }) {
  const updateTenant = useUpdateTenant(tenant.id)
  const [unmappedErrors, setUnmappedErrors] = useState<string[]>([])
  const isJuridica = tenant.person_type === 'juridica'
  const schema = useMemo(() => createUpdateTenantSchema(tenant.person_type), [tenant.person_type])
  const {
    register,
    handleSubmit,
    control,
    setError,
    reset,
    getValues,
    formState: { errors, isDirty },
  } = useForm<UpdateTenantFormInput, unknown, UpdateTenantFormValues>({
    resolver: zodResolver(schema),
    defaultValues: toUpdateTenantForm(tenant),
    mode: 'onTouched',
  })
  const unsavedChangesDialog = useUnsavedChangesGuard(isDirty)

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
      const response = await updateTenant.mutateAsync(toUpdateTenantRequest(values, tenant))
      reset(getValues())
      toast.success(response.message)
    } catch (error) {
      applyServerErrors(error)
    }
  })

  return (
    <form onSubmit={onSubmit} noValidate className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:p-8">
      {updateTenant.isError && (
        <Alert tone="error" title="No se pudo guardar el espacio de trabajo" className="mb-8">
          <p>{describeApiError(updateTenant.error)}</p>
          {unmappedErrors.length > 0 && (
            <ul className="mt-2 list-disc pl-5">
              {unmappedErrors.map((message) => (
                <li key={message}>{message}</li>
              ))}
            </ul>
          )}
        </Alert>
      )}

      <FormSection title="Identificación" description="El tipo de persona y la identificación no se pueden cambiar.">
        <dl className="grid gap-4 rounded-xl border border-slate-200 bg-slate-50/60 p-4 text-sm sm:col-span-6 sm:grid-cols-2">
          <div>
            <dt className="text-xs font-medium text-slate-500">Tipo de persona</dt>
            <dd className="mt-1 text-slate-900">{personTypeLabels[tenant.person_type]}</dd>
          </div>
          <div>
            <dt className="text-xs font-medium text-slate-500">{isJuridica ? 'NIT' : 'Cédula de ciudadanía'}</dt>
            <dd className="mt-1">
              <TenantDocument tenant={tenant} />
            </dd>
          </div>
        </dl>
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
          <TextField label="Razón social" required className="sm:col-span-6" error={errors.legal_name?.message} {...register('legal_name')} />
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

      {unsavedChangesDialog}

      <div className="mt-8 flex flex-col-reverse gap-3 border-t border-slate-200 pt-6 sm:flex-row sm:justify-end">
        <Link to="/admin/tenants" className={secondaryLinkClassName}>
          Volver al listado
        </Link>
        <Button type="submit" isLoading={updateTenant.isPending} disabled={!isDirty}>
          {updateTenant.isPending ? 'Guardando…' : 'Guardar cambios'}
        </Button>
      </div>
    </form>
  )
}

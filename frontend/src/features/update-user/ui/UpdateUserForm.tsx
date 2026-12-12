import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm, type FieldPath } from 'react-hook-form'
import { Link } from 'react-router'
import { UserRoleField, type TenantUserDetail } from '@/entities/user'
import { ApiError, describeApiError } from '@/shared/api'
import { maxCcLength } from '@/shared/lib/identity-document'
import { toast } from '@/shared/lib/toast'
import { Alert } from '@/shared/ui/Alert'
import { Button } from '@/shared/ui/Button'
import { FormSection } from '@/shared/ui/FormSection'
import { TextField } from '@/shared/ui/TextField'
import { useUnsavedChangesGuard } from '@/shared/ui/useUnsavedChangesGuard'
import { useUpdateUser } from '../api/update-user'
import { toUpdateUserRequest } from '../model/to-update-user-request'
import { toUpdateUserForm, updateUserSchema, type UpdateUserFormInput, type UpdateUserFormValues } from '../model/update-user-schema'

type FormField = FieldPath<UpdateUserFormInput>

const formFields = new Set<string>(['full_name', 'document_number', 'role'])

function toFormField(key: string): FormField | undefined {
  return formFields.has(key) ? (key as FormField) : undefined
}

const secondaryLinkClassName =
  'inline-flex h-10 items-center justify-center rounded-lg bg-white px-4 text-sm font-medium text-slate-700 shadow-sm ring-1 ring-inset ring-slate-300 transition-colors hover:bg-slate-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-slate-400'

interface UpdateUserFormProps {
  tenantId: string
  user: TenantUserDetail
  isSelf: boolean
  backTo: string
}

export function UpdateUserForm({ tenantId, user, isSelf, backTo }: UpdateUserFormProps) {
  const updateUser = useUpdateUser(tenantId, user.id)
  const [unmappedErrors, setUnmappedErrors] = useState<string[]>([])
  const {
    register,
    handleSubmit,
    setError,
    reset,
    getValues,
    formState: { errors, isDirty },
  } = useForm<UpdateUserFormInput, unknown, UpdateUserFormValues>({
    resolver: zodResolver(updateUserSchema),
    defaultValues: toUpdateUserForm(user),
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
      const response = await updateUser.mutateAsync(toUpdateUserRequest(values, user, isSelf))
      reset(getValues())
      toast.success(response.message)
    } catch (error) {
      applyServerErrors(error)
    }
  })

  return (
    <form onSubmit={onSubmit} noValidate className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:p-8">
      {updateUser.isError && (
        <Alert tone="error" title="No se pudo guardar el usuario" className="mb-8">
          <p>{describeApiError(updateUser.error)}</p>
          {unmappedErrors.length > 0 && (
            <ul className="mt-2 list-disc pl-5">
              {unmappedErrors.map((message) => (
                <li key={message}>{message}</li>
              ))}
            </ul>
          )}
        </Alert>
      )}

      <FormSection title="Acceso" description="El correo identifica la cuenta de la persona y no se puede cambiar.">
        <dl className="rounded-xl border border-slate-200 bg-slate-50/60 p-4 text-sm sm:col-span-6">
          <dt className="text-xs font-medium text-slate-500">Correo electrónico</dt>
          <dd className="mt-1 break-all text-slate-900">{user.email}</dd>
        </dl>
      </FormSection>

      <FormSection title="Datos de la persona" description="Así aparecerá en el espacio de trabajo y en sus cotizaciones.">
        <TextField
          label="Nombre completo"
          required
          autoComplete="off"
          className="sm:col-span-4"
          error={errors.full_name?.message}
          {...register('full_name')}
        />
        <TextField
          label="Cédula"
          required
          inputMode="numeric"
          maxLength={maxCcLength}
          hint="Entre 6 y 10 dígitos."
          className="sm:col-span-2"
          error={errors.document_number?.message}
          {...register('document_number')}
        />
      </FormSection>

      <FormSection title="Rol" description="Define qué puede hacer la persona dentro de este espacio de trabajo.">
        <UserRoleField
          registration={register('role')}
          error={errors.role?.message}
          disabled={isSelf}
          hint={isSelf ? 'No puedes cambiar tu propio rol. Pídeselo a otro administrador.' : undefined}
        />
      </FormSection>

      {unsavedChangesDialog}

      <div className="mt-8 flex flex-col-reverse gap-3 border-t border-slate-200 pt-6 sm:flex-row sm:justify-end">
        <Link to={backTo} className={secondaryLinkClassName}>
          Volver al listado
        </Link>
        <Button type="submit" isLoading={updateUser.isPending} disabled={!isDirty}>
          {updateUser.isPending ? 'Guardando…' : 'Guardar cambios'}
        </Button>
      </div>
    </form>
  )
}

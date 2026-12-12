import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm, type FieldPath } from 'react-hook-form'
import { Link } from 'react-router'
import { UserRoleField } from '@/entities/user'
import { ApiError, describeApiError } from '@/shared/api'
import { generatePassword } from '@/shared/lib/generate-password'
import { toast } from '@/shared/lib/toast'
import { maxCcLength } from '@/shared/lib/identity-document'
import { Alert } from '@/shared/ui/Alert'
import { Button } from '@/shared/ui/Button'
import { FormSection } from '@/shared/ui/FormSection'
import { TextField } from '@/shared/ui/TextField'
import { useUnsavedChangesGuard } from '@/shared/ui/useUnsavedChangesGuard'
import { useCreateUser } from '../api/create-user'
import { createUserSchema, emptyCreateUserForm, type CreateUserFormInput, type CreateUserFormValues } from '../model/create-user-schema'
import { describeCreatedUser } from '../model/describe-created-user'
import { toCreateUserRequest } from '../model/to-create-user-request'

type FormField = FieldPath<CreateUserFormInput>

const formFields = new Set<string>(['full_name', 'document_number', 'email', 'role', 'temporary_password'])

function toFormField(key: string): FormField | undefined {
  return formFields.has(key) ? (key as FormField) : undefined
}

const conflictFieldByCode: Record<string, FormField> = {
  'user.already_in_tenant': 'email',
  'user.inactive_in_tenant': 'email',
  'user.email_already_registered': 'email',
}

const secondaryLinkClassName =
  'inline-flex h-10 items-center justify-center rounded-lg bg-white px-4 text-sm font-medium text-slate-700 shadow-sm ring-1 ring-inset ring-slate-300 transition-colors hover:bg-slate-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-slate-400'

interface CreateUserFormProps {
  tenantId: string
  cancelTo: string
  onCreated: () => void
}

export function CreateUserForm({ tenantId, cancelTo, onCreated }: CreateUserFormProps) {
  const createUser = useCreateUser(tenantId)
  const [unmappedErrors, setUnmappedErrors] = useState<string[]>([])
  const [isPasswordVisible, setIsPasswordVisible] = useState(false)
  const {
    register,
    handleSubmit,
    setError,
    setValue,
    formState: { errors, isDirty },
  } = useForm<CreateUserFormInput, unknown, CreateUserFormValues>({
    resolver: zodResolver(createUserSchema),
    defaultValues: emptyCreateUserForm,
    mode: 'onTouched',
  })
  const unsavedChangesDialog = useUnsavedChangesGuard(isDirty && !createUser.isSuccess)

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
    const request = toCreateUserRequest(values)
    try {
      const response = await createUser.mutateAsync(request)
      toast.success(response.message, describeCreatedUser(response.results, request.email))
      onCreated()
    } catch (error) {
      applyServerErrors(error)
    }
  })

  function handleGeneratePassword() {
    setValue('temporary_password', generatePassword(), { shouldValidate: true, shouldDirty: true })
    setIsPasswordVisible(true)
  }

  return (
    <form onSubmit={onSubmit} noValidate className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:p-8">
      {createUser.isError && (
        <Alert tone="error" title="No se pudo crear el usuario" className="mb-8">
          <p>{describeApiError(createUser.error)}</p>
          {unmappedErrors.length > 0 && (
            <ul className="mt-2 list-disc pl-5">
              {unmappedErrors.map((message) => (
                <li key={message}>{message}</li>
              ))}
            </ul>
          )}
        </Alert>
      )}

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
        <UserRoleField registration={register('role')} error={errors.role?.message} />
      </FormSection>

      <FormSection
        title="Acceso"
        description="Si el correo ya tiene cuenta en QuoteHub se vincula a este espacio y conserva su contraseña actual."
      >
        <TextField
          label="Correo electrónico"
          required
          type="email"
          autoComplete="off"
          className="sm:col-span-6"
          error={errors.email?.message}
          {...register('email')}
        />
        <TextField
          label="Contraseña temporal"
          required
          type={isPasswordVisible ? 'text' : 'password'}
          autoComplete="new-password"
          hint="Mínimo 8 caracteres. La persona deberá cambiarla en su primer ingreso."
          className="sm:col-span-6"
          error={errors.temporary_password?.message}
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
          {...register('temporary_password')}
        />
      </FormSection>

      {unsavedChangesDialog}

      <div className="mt-8 flex flex-col-reverse gap-3 border-t border-slate-200 pt-6 sm:flex-row sm:justify-end">
        <Link to={cancelTo} className={secondaryLinkClassName}>
          Cancelar
        </Link>
        <Button type="submit" isLoading={createUser.isPending}>
          {createUser.isPending ? 'Creando…' : 'Crear usuario'}
        </Button>
      </div>
    </form>
  )
}

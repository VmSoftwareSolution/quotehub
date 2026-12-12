import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm, type FieldPath } from 'react-hook-form'
import { Link } from 'react-router'
import {
  ClientContactFields,
  clientConflictFieldByCode,
  clientFormFields,
  clientFormSchema,
  ClientIdentificationFields,
  ClientLocationFields,
  emptyClientForm,
  type ClientFormInput,
  type ClientFormValues,
} from '@/entities/client'
import { ApiError, describeApiError } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { Alert } from '@/shared/ui/Alert'
import { Button } from '@/shared/ui/Button'
import { FormSection } from '@/shared/ui/FormSection'
import { useUnsavedChangesGuard } from '@/shared/ui/useUnsavedChangesGuard'
import { useCreateClient } from '../api/create-client'
import { toCreateClientRequest } from '../model/to-create-client-request'

type FormField = FieldPath<ClientFormInput>

function toFormField(key: string): FormField | undefined {
  return clientFormFields.has(key) ? (key as FormField) : undefined
}

const secondaryLinkClassName =
  'inline-flex h-10 items-center justify-center rounded-lg bg-white px-4 text-sm font-medium text-slate-700 shadow-sm ring-1 ring-inset ring-slate-300 transition-colors hover:bg-slate-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-slate-400'

interface CreateClientFormProps {
  tenantId: string
  cancelTo: string
  onCreated: (clientId: string) => void
}

export function CreateClientForm({ tenantId, cancelTo, onCreated }: CreateClientFormProps) {
  const createClient = useCreateClient(tenantId)
  const [unmappedErrors, setUnmappedErrors] = useState<string[]>([])
  const {
    register,
    handleSubmit,
    control,
    setError,
    clearErrors,
    formState: { errors, isDirty },
  } = useForm<ClientFormInput, unknown, ClientFormValues>({
    resolver: zodResolver(clientFormSchema),
    defaultValues: emptyClientForm,
    mode: 'onTouched',
  })
  const unsavedChangesDialog = useUnsavedChangesGuard(isDirty && !createClient.isSuccess)

  function applyServerErrors(error: unknown) {
    if (!(error instanceof ApiError)) {
      return
    }
    const conflictField = error.problem.code ? clientConflictFieldByCode[error.problem.code] : undefined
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
      const response = await createClient.mutateAsync(toCreateClientRequest(values))
      toast.success(response.message, `${values.name} ya está disponible para tus cuentas de cobro.`)
      onCreated(response.results.client_id)
    } catch (error) {
      applyServerErrors(error)
    }
  })

  return (
    <form onSubmit={onSubmit} noValidate className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:p-8">
      {createClient.isError && (
        <Alert tone="error" title="No se pudo crear el cliente" className="mb-8">
          <p>{describeApiError(createClient.error)}</p>
          {unmappedErrors.length > 0 && (
            <ul className="mt-2 list-disc pl-5">
              {unmappedErrors.map((message) => (
                <li key={message}>{message}</li>
              ))}
            </ul>
          )}
        </Alert>
      )}

      <FormSection title="Identificación" description="El documento es único en el espacio de trabajo.">
        <ClientIdentificationFields
          control={control}
          register={register}
          onDocumentTypeChange={() => clearErrors(['document_number', 'verification_digit'])}
          errors={errors}
        />
      </FormSection>

      <FormSection title="Ubicación" description="Dirección y ciudad del cliente tal como aparecerán en la cuenta de cobro.">
        <ClientLocationFields register={register} errors={errors} />
      </FormSection>

      <FormSection title="Contacto" description="Persona a quien le envías las cuentas de cobro. Todos los campos son opcionales.">
        <ClientContactFields register={register} errors={errors} />
      </FormSection>

      {unsavedChangesDialog}

      <div className="mt-8 flex flex-col-reverse gap-3 border-t border-slate-200 pt-6 sm:flex-row sm:justify-end">
        <Link to={cancelTo} className={secondaryLinkClassName}>
          Cancelar
        </Link>
        <Button type="submit" isLoading={createClient.isPending}>
          {createClient.isPending ? 'Creando…' : 'Crear cliente'}
        </Button>
      </div>
    </form>
  )
}

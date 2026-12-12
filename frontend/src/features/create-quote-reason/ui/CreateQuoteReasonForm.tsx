import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm, type FieldPath } from 'react-hook-form'
import { Link } from 'react-router'
import {
  conflictFieldByCode,
  emptyQuoteReasonForm,
  QuoteReasonFormFields,
  quoteReasonFormFields,
  quoteReasonFormSchema,
  type QuoteReasonFormInput,
  type QuoteReasonFormValues,
} from '@/entities/quote-reason'
import { ApiError, describeApiError } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { Alert } from '@/shared/ui/Alert'
import { Button } from '@/shared/ui/Button'
import { FormSection } from '@/shared/ui/FormSection'
import { useUnsavedChangesGuard } from '@/shared/ui/useUnsavedChangesGuard'
import { useCreateQuoteReason } from '../api/create-quote-reason'
import { toCreateQuoteReasonRequest } from '../model/to-create-quote-reason-request'

type FormField = FieldPath<QuoteReasonFormInput>

function toFormField(key: string): FormField | undefined {
  return quoteReasonFormFields.has(key) ? (key as FormField) : undefined
}

const secondaryLinkClassName =
  'inline-flex h-10 items-center justify-center rounded-lg bg-white px-4 text-sm font-medium text-slate-700 shadow-sm ring-1 ring-inset ring-slate-300 transition-colors hover:bg-slate-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-slate-400'

interface CreateQuoteReasonFormProps {
  tenantId: string
  cancelTo: string
  onCreated: () => void
}

export function CreateQuoteReasonForm({ tenantId, cancelTo, onCreated }: CreateQuoteReasonFormProps) {
  const createQuoteReason = useCreateQuoteReason(tenantId)
  const [unmappedErrors, setUnmappedErrors] = useState<string[]>([])
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isDirty },
  } = useForm<QuoteReasonFormInput, unknown, QuoteReasonFormValues>({
    resolver: zodResolver(quoteReasonFormSchema),
    defaultValues: emptyQuoteReasonForm,
    mode: 'onTouched',
  })
  const unsavedChangesDialog = useUnsavedChangesGuard(isDirty && !createQuoteReason.isSuccess)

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
      const response = await createQuoteReason.mutateAsync(toCreateQuoteReasonRequest(values))
      toast.success(response.message, `${values.name} (${values.abbreviation}) ya está disponible para las cotizaciones.`)
      onCreated()
    } catch (error) {
      applyServerErrors(error)
    }
  })

  return (
    <form onSubmit={onSubmit} noValidate className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:p-8">
      {createQuoteReason.isError && (
        <Alert tone="error" title="No se pudo crear el motivo" className="mb-8">
          <p>{describeApiError(createQuoteReason.error)}</p>
          {unmappedErrors.length > 0 && (
            <ul className="mt-2 list-disc pl-5">
              {unmappedErrors.map((message) => (
                <li key={message}>{message}</li>
              ))}
            </ul>
          )}
        </Alert>
      )}

      <FormSection
        title="Datos del motivo"
        description="El nombre y la abreviación son únicos en el espacio de trabajo. La abreviación identifica el motivo en cada cotización."
      >
        <QuoteReasonFormFields register={register} errors={errors} />
      </FormSection>

      {unsavedChangesDialog}

      <div className="mt-8 flex flex-col-reverse gap-3 border-t border-slate-200 pt-6 sm:flex-row sm:justify-end">
        <Link to={cancelTo} className={secondaryLinkClassName}>
          Cancelar
        </Link>
        <Button type="submit" isLoading={createQuoteReason.isPending}>
          {createQuoteReason.isPending ? 'Creando…' : 'Crear motivo'}
        </Button>
      </div>
    </form>
  )
}

import { zodResolver } from '@hookform/resolvers/zod'
import { useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { useForm, type FieldPath } from 'react-hook-form'
import { Link } from 'react-router'
import { activeClientsFilter, toClientOption, useClients } from '@/entities/client'
import {
  QuoteConceptFields,
  QuoteConcurrencyAlert,
  quoteConflictFieldByCode,
  quoteErrorCodes,
  quoteFormFields,
  quoteFormSchema,
  QuotePartiesFields,
  quoteQueryKeys,
  toQuoteForm,
  type QuoteDetail,
  type QuoteFormInput,
  type QuoteFormValues,
  type QuoteOption,
} from '@/entities/quote'
import { activeQuoteReasonsFilter, toQuoteReasonOption, useQuoteReasons } from '@/entities/quote-reason'
import { ApiError, describeApiError, hasErrorCode } from '@/shared/api'
import { toast } from '@/shared/lib/toast'
import { Alert } from '@/shared/ui/Alert'
import { Button } from '@/shared/ui/Button'
import { FormSection } from '@/shared/ui/FormSection'
import { Skeleton } from '@/shared/ui/Skeleton'
import { useUnsavedChangesGuard } from '@/shared/ui/useUnsavedChangesGuard'
import { useUpdateQuote } from '../api/update-quote'
import { toUpdateQuoteRequest } from '../model/to-update-quote-request'
import { withCurrentOption } from '../model/with-current-option'

type FormField = FieldPath<QuoteFormInput>

function toFormField(key: string): FormField | undefined {
  return quoteFormFields.has(key) ? (key as FormField) : undefined
}

const secondaryLinkClassName =
  'inline-flex h-10 items-center justify-center rounded-lg bg-white px-4 text-sm font-medium text-slate-700 shadow-sm ring-1 ring-inset ring-slate-300 transition-colors hover:bg-slate-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-slate-400'

interface UpdateQuoteFormProps {
  tenantId: string
  quote: QuoteDetail
  backTo: string
  onSaved: () => void
}

export function UpdateQuoteForm({ tenantId, quote, backTo, onSaved }: UpdateQuoteFormProps) {
  const clients = useClients(tenantId, activeClientsFilter)
  const quoteReasons = useQuoteReasons(tenantId, activeQuoteReasonsFilter)
  const failedQuery = [clients, quoteReasons].find((query) => query.isError)

  if (failedQuery) {
    return (
      <Alert tone="error" title="No se pudo preparar el formulario">
        <p>{describeApiError(failedQuery.error)}</p>
        <Button
          variant="secondary"
          size="sm"
          className="mt-3"
          onClick={() => {
            void clients.refetch()
            void quoteReasons.refetch()
          }}
        >
          Reintentar
        </Button>
      </Alert>
    )
  }

  if (!clients.data || !quoteReasons.data) {
    return (
      <div role="status" aria-label="Preparando el formulario" className="space-y-4 rounded-2xl border border-slate-200 bg-white p-8 shadow-sm">
        {Array.from({ length: 6 }, (_, index) => (
          <Skeleton key={index} className="h-10 w-full" />
        ))}
      </div>
    )
  }

  const clientOptions = withCurrentOption(clients.data.results.items.map(toClientOption), toClientOption(quote.client), quote.client.is_active)
  const quoteReasonOptions = withCurrentOption(
    quoteReasons.data.results.items.map(toQuoteReasonOption),
    toQuoteReasonOption(quote.quote_reason),
    quote.quote_reason.is_active,
  )

  return (
    <UpdateQuoteFormContent
      tenantId={tenantId}
      quote={quote}
      backTo={backTo}
      clientOptions={clientOptions}
      quoteReasonOptions={quoteReasonOptions}
      onSaved={onSaved}
    />
  )
}

interface UpdateQuoteFormContentProps extends UpdateQuoteFormProps {
  clientOptions: QuoteOption[]
  quoteReasonOptions: QuoteOption[]
}

function UpdateQuoteFormContent({ tenantId, quote, backTo, clientOptions, quoteReasonOptions, onSaved }: UpdateQuoteFormContentProps) {
  const queryClient = useQueryClient()
  const updateQuote = useUpdateQuote(tenantId, quote.id)
  const [unmappedErrors, setUnmappedErrors] = useState<string[]>([])
  const [isReloading, setIsReloading] = useState(false)
  const {
    register,
    handleSubmit,
    control,
    setError,
    reset,
    formState: { errors, isDirty },
  } = useForm<QuoteFormInput, unknown, QuoteFormValues>({
    resolver: zodResolver(quoteFormSchema),
    defaultValues: toQuoteForm(quote),
    mode: 'onTouched',
  })
  const hasConcurrencyConflict = hasErrorCode(updateQuote.error, quoteErrorCodes.concurrencyConflict)
  const unsavedChangesDialog = useUnsavedChangesGuard(isDirty && !updateQuote.isSuccess && !isReloading)

  function applyServerErrors(error: unknown) {
    if (!(error instanceof ApiError)) {
      return
    }
    const conflictField = error.problem.code ? quoteConflictFieldByCode[error.problem.code] : undefined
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
      const response = await updateQuote.mutateAsync(toUpdateQuoteRequest(values, quote))
      reset(values)
      toast.success(response.message)
      onSaved()
    } catch (error) {
      applyServerErrors(error)
    }
  })

  async function reload() {
    setIsReloading(true)
    await queryClient.invalidateQueries({ queryKey: quoteQueryKeys.detail(tenantId, quote.id) })
    setIsReloading(false)
  }

  return (
    <form onSubmit={onSubmit} noValidate className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:p-8">
      {hasConcurrencyConflict && <QuoteConcurrencyAlert onReload={() => void reload()} isReloading={isReloading} className="mb-8" />}

      {updateQuote.isError && !hasConcurrencyConflict && (
        <Alert tone="error" title="No se pudo guardar la cuenta de cobro" className="mb-8">
          <p>{describeApiError(updateQuote.error)}</p>
          {unmappedErrors.length > 0 && (
            <ul className="mt-2 list-disc pl-5">
              {unmappedErrors.map((message) => (
                <li key={message}>{message}</li>
              ))}
            </ul>
          )}
        </Alert>
      )}

      <FormSection title="Cliente y emisión" description="A quién le cobras, por qué motivo y dónde y cuándo se emite el documento.">
        <QuotePartiesFields register={register} errors={errors} clientOptions={clientOptions} quoteReasonOptions={quoteReasonOptions} />
      </FormSection>

      <FormSection title="Concepto" description="El valor y la descripción del servicio que cobras. El valor en letras se genera automáticamente.">
        <QuoteConceptFields control={control} register={register} errors={errors} />
      </FormSection>

      {unsavedChangesDialog}

      <div className="mt-8 flex flex-col-reverse gap-3 border-t border-slate-200 pt-6 sm:flex-row sm:justify-end">
        <Link to={backTo} className={secondaryLinkClassName}>
          Volver a la cuenta de cobro
        </Link>
        <Button type="submit" isLoading={updateQuote.isPending} disabled={!isDirty || hasConcurrencyConflict}>
          {updateQuote.isPending ? 'Guardando…' : 'Guardar cambios'}
        </Button>
      </div>
    </form>
  )
}

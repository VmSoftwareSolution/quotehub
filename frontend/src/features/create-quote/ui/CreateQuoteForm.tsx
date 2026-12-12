import { zodResolver } from '@hookform/resolvers/zod'
import { useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { useForm, type FieldPath } from 'react-hook-form'
import { Link } from 'react-router'
import { billingProfileQueryKeys, BillingProfileMissingNotice, useBillingProfile } from '@/entities/billing-profile'
import { activeClientsFilter, toClientOption, useClients } from '@/entities/client'
import {
  formatQuoteNumber,
  QuoteConceptFields,
  quoteConflictFieldByCode,
  quoteErrorCodes,
  quoteFormFields,
  quoteFormSchema,
  QuotePartiesFields,
  toNewQuoteForm,
  type QuoteFormInput,
  type QuoteFormValues,
  type QuoteOption,
} from '@/entities/quote'
import { activeQuoteReasonsFilter, toQuoteReasonOption, useQuoteReasons } from '@/entities/quote-reason'
import { ApiError, describeApiError, hasErrorCode, isRejectedByServer } from '@/shared/api'
import { todayIsoDate } from '@/shared/lib/local-date'
import { toast } from '@/shared/lib/toast'
import { useIdempotencyKey } from '@/shared/lib/use-idempotency-key'
import { Alert } from '@/shared/ui/Alert'
import { Button } from '@/shared/ui/Button'
import { FormSection } from '@/shared/ui/FormSection'
import { Skeleton } from '@/shared/ui/Skeleton'
import { useUnsavedChangesGuard } from '@/shared/ui/useUnsavedChangesGuard'
import { useCreateQuote } from '../api/create-quote'
import { toCreateQuoteRequest } from '../model/to-create-quote-request'

type FormField = FieldPath<QuoteFormInput>

function toFormField(key: string): FormField | undefined {
  return quoteFormFields.has(key) ? (key as FormField) : undefined
}

const secondaryLinkClassName =
  'inline-flex h-10 items-center justify-center rounded-lg bg-white px-4 text-sm font-medium text-slate-700 shadow-sm ring-1 ring-inset ring-slate-300 transition-colors hover:bg-slate-50 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-slate-400'

const inlineLinkClassName = 'font-medium text-indigo-600 hover:text-indigo-500'

interface CreateQuoteFormPaths {
  cancel: string
  newClient: string
  newQuoteReason: string
  billingProfile: string
}

interface CreateQuoteFormProps {
  tenantId: string
  initialClientId: string
  paths: CreateQuoteFormPaths
  canConfigureBillingProfile: boolean
  onCreated: (quoteId: string) => void
}

export function CreateQuoteForm({ tenantId, initialClientId, paths, canConfigureBillingProfile, onCreated }: CreateQuoteFormProps) {
  const billingProfile = useBillingProfile(tenantId)
  const clients = useClients(tenantId, activeClientsFilter)
  const quoteReasons = useQuoteReasons(tenantId, activeQuoteReasonsFilter)
  const failedQuery = [billingProfile, clients, quoteReasons].find((query) => query.isError)

  if (failedQuery) {
    return (
      <Alert tone="error" title="No se pudo preparar el formulario">
        <p>{describeApiError(failedQuery.error)}</p>
        <Button
          variant="secondary"
          size="sm"
          className="mt-3"
          onClick={() => {
            void billingProfile.refetch()
            void clients.refetch()
            void quoteReasons.refetch()
          }}
        >
          Reintentar
        </Button>
      </Alert>
    )
  }

  if (!billingProfile.data || !clients.data || !quoteReasons.data) {
    return <QuoteFormSkeleton />
  }

  if (!billingProfile.data.profile) {
    return <BillingProfileMissingNotice configurePath={paths.billingProfile} canConfigure={canConfigureBillingProfile} />
  }

  const clientResult = clients.data.results
  const quoteReasonResult = quoteReasons.data.results
  const clientOptions = clientResult.items.map(toClientOption)
  const quoteReasonOptions = quoteReasonResult.items.map(toQuoteReasonOption)

  return (
    <CreateQuoteFormContent
      tenantId={tenantId}
      paths={paths}
      issueCity={billingProfile.data.profile.city}
      initialClientId={clientOptions.some((option) => option.id === initialClientId) ? initialClientId : ''}
      clientOptions={clientOptions}
      quoteReasonOptions={quoteReasonOptions}
      hasMoreClients={clientResult.total_count > clientResult.items.length}
      onCreated={onCreated}
    />
  )
}

interface CreateQuoteFormContentProps {
  tenantId: string
  paths: CreateQuoteFormPaths
  issueCity: string
  initialClientId: string
  clientOptions: QuoteOption[]
  quoteReasonOptions: QuoteOption[]
  hasMoreClients: boolean
  onCreated: (quoteId: string) => void
}

function CreateQuoteFormContent({
  tenantId,
  paths,
  issueCity,
  initialClientId,
  clientOptions,
  quoteReasonOptions,
  hasMoreClients,
  onCreated,
}: CreateQuoteFormContentProps) {
  const queryClient = useQueryClient()
  const createQuote = useCreateQuote(tenantId)
  const [idempotencyKey, renewIdempotencyKey] = useIdempotencyKey()
  const [unmappedErrors, setUnmappedErrors] = useState<string[]>([])
  const {
    register,
    handleSubmit,
    control,
    setError,
    formState: { errors, isDirty },
  } = useForm<QuoteFormInput, unknown, QuoteFormValues>({
    resolver: zodResolver(quoteFormSchema),
    defaultValues: toNewQuoteForm({ clientId: initialClientId, issueCity, issueDate: todayIsoDate() }),
    mode: 'onTouched',
  })
  const unsavedChangesDialog = useUnsavedChangesGuard(isDirty && !createQuote.isSuccess)

  function applyServerErrors(error: unknown) {
    if (!(error instanceof ApiError)) {
      return
    }
    if (hasErrorCode(error, quoteErrorCodes.billingProfileMissing)) {
      void queryClient.invalidateQueries({ queryKey: billingProfileQueryKeys.detail(tenantId) })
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
      const response = await createQuote.mutateAsync({ request: toCreateQuoteRequest(values), idempotencyKey })
      toast.success(response.message, `Cuenta de cobro N.º ${formatQuoteNumber(response.results.number)}.`)
      onCreated(response.results.quote_id)
    } catch (error) {
      if (isRejectedByServer(error)) {
        renewIdempotencyKey()
      }
      applyServerErrors(error)
    }
  })

  const clientHint =
    clientOptions.length === 0 ? (
      'No hay clientes activos. Crea uno con «Nuevo cliente».'
    ) : hasMoreClients ? (
      `Se muestran los primeros ${clientOptions.length} clientes activos en orden alfabético.`
    ) : undefined

  const quoteReasonHint =
    quoteReasonOptions.length === 0 ? (
      <>
        No hay motivos activos.{' '}
        <Link to={paths.newQuoteReason} className={inlineLinkClassName}>
          Crear motivo
        </Link>
      </>
    ) : undefined

  return (
    <form onSubmit={onSubmit} noValidate className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:p-8">
      {createQuote.isError && (
        <Alert tone="error" title="No se pudo crear la cuenta de cobro" className="mb-8">
          <p>{describeApiError(createQuote.error)}</p>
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
        <QuotePartiesFields
          register={register}
          errors={errors}
          clientOptions={clientOptions}
          quoteReasonOptions={quoteReasonOptions}
          clientHint={clientHint}
          quoteReasonHint={quoteReasonHint}
          clientAction={
            <Link to={paths.newClient} className={`text-xs ${inlineLinkClassName}`}>
              + Nuevo cliente
            </Link>
          }
        />
      </FormSection>

      <FormSection title="Concepto" description="El valor y la descripción del servicio que cobras. El valor en letras se genera automáticamente.">
        <QuoteConceptFields control={control} register={register} errors={errors} />
      </FormSection>

      {unsavedChangesDialog}

      <div className="mt-8 flex flex-col-reverse gap-3 border-t border-slate-200 pt-6 sm:flex-row sm:justify-end">
        <Link to={paths.cancel} className={secondaryLinkClassName}>
          Cancelar
        </Link>
        <Button type="submit" isLoading={createQuote.isPending}>
          {createQuote.isPending ? 'Creando…' : 'Crear cuenta de cobro'}
        </Button>
      </div>
    </form>
  )
}

function QuoteFormSkeleton() {
  return (
    <div role="status" aria-label="Preparando el formulario" className="space-y-4 rounded-2xl border border-slate-200 bg-white p-8 shadow-sm">
      {Array.from({ length: 6 }, (_, index) => (
        <Skeleton key={index} className="h-10 w-full" />
      ))}
    </div>
  )
}

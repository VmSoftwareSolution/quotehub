import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm, type FieldPath } from 'react-hook-form'
import { formatQuoteNumber, quoteErrorCodes, type QuoteDetail } from '@/entities/quote'
import { ApiError, describeApiError, hasErrorCode, isRejectedByServer } from '@/shared/api'
import { formatCurrency } from '@/shared/lib/format-currency'
import { todayIsoDate } from '@/shared/lib/local-date'
import { toast } from '@/shared/lib/toast'
import { useIdempotencyKey } from '@/shared/lib/use-idempotency-key'
import { FilePicker } from '@/shared/ui/FilePicker'
import { FormDialog } from '@/shared/ui/FormDialog'
import { TextAreaField } from '@/shared/ui/TextAreaField'
import { TextField } from '@/shared/ui/TextField'
import { useRegisterPayment } from '../api/register-payment'
import {
  maxPaymentNoteLength,
  registerPaymentFormFields,
  registerPaymentSchema,
  type RegisterPaymentFormInput,
  type RegisterPaymentFormValues,
} from '../model/register-payment-schema'
import { maxPaymentAttachments, paymentAttachmentAccept, validatePaymentAttachments } from '../model/payment-attachments'
import { toRegisterPaymentFormData } from '../model/to-register-payment-request'

type FormField = FieldPath<RegisterPaymentFormInput>

function toFormField(key: string): FormField | undefined {
  return registerPaymentFormFields.has(key) ? (key as FormField) : undefined
}

interface RegisterPaymentDialogProps {
  tenantId: string
  quote: QuoteDetail
  open: boolean
  onClose: () => void
  onConcurrencyConflict: () => void
}

export function RegisterPaymentDialog({ tenantId, quote, open, onClose, onConcurrencyConflict }: RegisterPaymentDialogProps) {
  const registerPayment = useRegisterPayment(tenantId, quote.id)
  const [idempotencyKey, renewIdempotencyKey] = useIdempotencyKey()
  const [today] = useState(todayIsoDate)
  const [schema] = useState(() => registerPaymentSchema(quote.balance, today))
  const [attachments, setAttachments] = useState<File[]>([])
  const [attachmentsError, setAttachmentsError] = useState<string | null>(null)
  const [hasTriedSubmit, setHasTriedSubmit] = useState(false)

  function changeAttachments(next: File[]) {
    setAttachments(next)
    if (hasTriedSubmit || next.length > 0) {
      setAttachmentsError(validatePaymentAttachments(next))
    }
  }
  const {
    register,
    handleSubmit,
    setError,
    setValue,
    formState: { errors },
  } = useForm<RegisterPaymentFormInput, unknown, RegisterPaymentFormValues>({
    resolver: zodResolver(schema),
    defaultValues: { amount: '', paid_on: today, note: '' },
    mode: 'onTouched',
  })

  function applyServerErrors(error: unknown) {
    if (!(error instanceof ApiError)) {
      return
    }
    Object.entries(error.fieldErrors).forEach(([key, messages], index) => {
      if (key.startsWith('attachments')) {
        setAttachmentsError(messages[0])
        return
      }
      const field = toFormField(key)
      if (field) {
        setError(field, { type: 'server', message: messages[0] }, { shouldFocus: index === 0 })
      }
    })
    if (hasErrorCode(error, 'quote.payment_exceeds_balance')) {
      setError('amount', { type: 'server', message: error.problem.title }, { shouldFocus: true })
    }
  }

  const submitForm = handleSubmit(async (values) => {
    const attachmentProblem = validatePaymentAttachments(attachments)
    if (attachmentProblem) {
      setAttachmentsError(attachmentProblem)
      return
    }
    try {
      const formData = toRegisterPaymentFormData(values, attachments, quote.version)
      const response = await registerPayment.mutateAsync({ formData, idempotencyKey })
      toast.success(response.message, `Abono de ${formatCurrency(Number(values.amount))} registrado.`)
      onClose()
    } catch (error) {
      if (hasErrorCode(error, quoteErrorCodes.concurrencyConflict)) {
        onClose()
        onConcurrencyConflict()
        return
      }
      if (isRejectedByServer(error)) {
        renewIdempotencyKey()
      }
      applyServerErrors(error)
    }
  })

  const showServerError = registerPayment.isError && !hasErrorCode(registerPayment.error, quoteErrorCodes.concurrencyConflict)

  return (
    <FormDialog
      open={open}
      title="Registrar abono"
      description={
        <>
          Cuenta de cobro N.º {formatQuoteNumber(quote.number)} · Saldo pendiente{' '}
          <span className="font-semibold tabular-nums text-slate-900">{formatCurrency(quote.balance)}</span>
        </>
      }
      submitLabel="Registrar abono"
      pendingLabel="Registrando…"
      isPending={registerPayment.isPending}
      error={showServerError ? describeApiError(registerPayment.error) : undefined}
      onSubmit={(event) => {
        setHasTriedSubmit(true)
        setAttachmentsError(validatePaymentAttachments(attachments))
        void submitForm(event)
      }}
      onClose={onClose}
    >
      <div className="grid gap-5 sm:grid-cols-2">
        <TextField
          label="Monto"
          required
          type="number"
          inputMode="decimal"
          min={0}
          step="0.01"
          autoFocus
          className="sm:col-span-2 [&_input]:tabular-nums"
          error={errors.amount?.message}
          hint={
            <button
              type="button"
              className="font-medium text-indigo-600 hover:text-indigo-500"
              onClick={() => setValue('amount', String(quote.balance), { shouldValidate: true, shouldDirty: true })}
            >
              Pagar saldo completo ({formatCurrency(quote.balance)})
            </button>
          }
          {...register('amount')}
        />
        <TextField label="Fecha del pago" required type="date" max={today} className="sm:col-span-1" error={errors.paid_on?.message} {...register('paid_on')} />
        <TextAreaField
          label="Nota"
          rows={2}
          maxLength={maxPaymentNoteLength}
          hint="Opcional. Ej. Transferencia Bancolombia, comprobante 12345."
          className="sm:col-span-2"
          error={errors.note?.message}
          {...register('note')}
        />
        <div className="sm:col-span-2">
          <FilePicker
            label="Comprobantes"
            required
            files={attachments}
            accept={paymentAttachmentAccept}
            maxFiles={maxPaymentAttachments}
            hint={`Fotos o capturas del pago (JPG, PNG, WEBP) o PDF. Hasta ${maxPaymentAttachments} archivos de máximo 5 MB cada uno.`}
            error={attachmentsError ?? undefined}
            disabled={registerPayment.isPending}
            onAdd={(added) => changeAttachments([...attachments, ...added])}
            onRemove={(index) => changeAttachments(attachments.filter((_, position) => position !== index))}
          />
        </div>
      </div>
    </FormDialog>
  )
}

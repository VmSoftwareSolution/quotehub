import { useWatch, type Control, type FieldErrors, type UseFormRegister } from 'react-hook-form'
import { maxCcLength, nitLength } from '@/shared/lib/identity-document'
import { RadioCard } from '@/shared/ui/RadioCard'
import { TextField } from '@/shared/ui/TextField'
import { clientLimits, type ClientFormInput } from '../model/client-form-schema'

interface ClientFormFieldsProps {
  control: Control<ClientFormInput>
  register: UseFormRegister<ClientFormInput>
  onDocumentTypeChange: () => void
  errors: FieldErrors<ClientFormInput>
}

export function ClientIdentificationFields({ control, register, onDocumentTypeChange, errors }: ClientFormFieldsProps) {
  const isNit = useWatch({ control, name: 'document_type' }) === 'nit'
  const documentTypeField = register('document_type', { onChange: onDocumentTypeChange })

  return (
    <>
      <fieldset className="grid gap-3 sm:col-span-6 sm:grid-cols-2">
        <legend className="mb-1.5 block text-sm font-medium text-slate-700">Tipo de documento</legend>
        <RadioCard {...documentTypeField} value="nit" title="NIT" description="Empresa o persona con NIT y dígito de verificación." />
        <RadioCard {...documentTypeField} value="cc" title="Cédula de ciudadanía" description="Persona natural identificada con cédula." />
      </fieldset>
      <TextField
        label={isNit ? 'Razón social' : 'Nombre completo'}
        required
        autoComplete="off"
        maxLength={clientLimits.name}
        hint="Así aparecerá en las cuentas de cobro."
        className="sm:col-span-6"
        error={errors.name?.message}
        {...register('name')}
      />
      <TextField
        label={isNit ? 'NIT' : 'Número de cédula'}
        required
        inputMode="numeric"
        autoComplete="off"
        maxLength={isNit ? nitLength : maxCcLength}
        hint={isNit ? `${nitLength} dígitos, sin dígito de verificación.` : 'Entre 6 y 10 dígitos, sin puntos ni espacios.'}
        className={isNit ? 'sm:col-span-4' : 'sm:col-span-6'}
        error={errors.document_number?.message}
        {...register('document_number')}
      />
      {isNit && (
        <TextField
          label="Dígito de verificación"
          required
          inputMode="numeric"
          autoComplete="off"
          maxLength={1}
          className="sm:col-span-2"
          error={errors.verification_digit?.message}
          {...register('verification_digit')}
        />
      )}
    </>
  )
}

export function ClientLocationFields({ register, errors }: Pick<ClientFormFieldsProps, 'register' | 'errors'>) {
  return (
    <>
      <TextField
        label="Dirección"
        required
        autoComplete="off"
        maxLength={clientLimits.address}
        className="sm:col-span-4"
        error={errors.address?.message}
        {...register('address')}
      />
      <TextField
        label="Ciudad"
        required
        autoComplete="off"
        maxLength={clientLimits.city}
        className="sm:col-span-2"
        error={errors.city?.message}
        {...register('city')}
      />
    </>
  )
}

export function ClientContactFields({ register, errors }: Pick<ClientFormFieldsProps, 'register' | 'errors'>) {
  return (
    <>
      <TextField
        label="Nombre del contacto"
        autoComplete="off"
        hint="Opcional."
        maxLength={clientLimits.contactName}
        className="sm:col-span-6"
        error={errors.contact_name?.message}
        {...register('contact_name')}
      />
      <TextField
        label="Correo del contacto"
        type="email"
        autoComplete="off"
        hint="Opcional."
        maxLength={clientLimits.contactEmail}
        className="sm:col-span-3"
        error={errors.contact_email?.message}
        {...register('contact_email')}
      />
      <TextField
        label="Teléfono del contacto"
        type="tel"
        autoComplete="off"
        hint="Opcional."
        maxLength={clientLimits.contactPhone}
        className="sm:col-span-3"
        error={errors.contact_phone?.message}
        {...register('contact_phone')}
      />
    </>
  )
}

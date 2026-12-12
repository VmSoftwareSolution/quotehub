import { useFieldArray, type Control, type FieldErrors, type UseFormRegister } from 'react-hook-form'
import { Button } from '@/shared/ui/Button'
import { TextField } from '@/shared/ui/TextField'
import { maxRuts, type CreateTenantFormInput, type CreateTenantFormValues } from '../model/create-tenant-schema'

interface RutsFieldProps {
  control: Control<CreateTenantFormInput, unknown, CreateTenantFormValues>
  register: UseFormRegister<CreateTenantFormInput>
  errors: FieldErrors<CreateTenantFormInput>
}

export function RutsField({ control, register, errors }: RutsFieldProps) {
  const { fields, append, remove } = useFieldArray({ control, name: 'ruts' })
  const canAdd = fields.length < maxRuts

  return (
    <fieldset className="sm:col-span-6">
      <legend className="mb-1.5 text-sm font-medium text-slate-700">RUT</legend>
      <p className="mb-3 text-xs text-slate-500">Opcional. Puedes registrar hasta {maxRuts}.</p>

      <div className="space-y-3">
        {fields.map((field, index) => (
          <div key={field.id} className="flex items-start gap-2">
            <TextField
              label={`RUT ${index + 1}`}
              className="flex-1 [&>label]:sr-only"
              error={errors.ruts?.[index]?.value?.message}
              {...register(`ruts.${index}.value`)}
            />
            <Button variant="ghost" className="mt-0.5" onClick={() => remove(index)} aria-label={`Quitar RUT ${index + 1}`}>
              Quitar
            </Button>
          </div>
        ))}
      </div>

      {errors.ruts?.message && <p className="mt-1.5 text-xs text-red-600">{errors.ruts.message}</p>}

      <Button
        variant="secondary"
        size="sm"
        className="mt-3"
        disabled={!canAdd}
        onClick={() => append({ value: '' }, { shouldFocus: true })}
      >
        + Agregar RUT
      </Button>
    </fieldset>
  )
}

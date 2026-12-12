import {
  useFieldArray,
  type ArrayPath,
  type Control,
  type FieldArray,
  type FieldValues,
  type Path,
  type UseFormRegister,
} from 'react-hook-form'
import { Button } from '@/shared/ui/Button'
import { TextField } from '@/shared/ui/TextField'
import { maxRutLength, maxRuts, type RutInput } from '../model/ruts'

interface RutsFormInput extends FieldValues {
  ruts: RutInput[]
}

interface RutsFieldProps<TInput extends RutsFormInput, TValues extends FieldValues> {
  control: Control<TInput, unknown, TValues>
  register: UseFormRegister<TInput>
  listError?: string
  itemError: (index: number) => string | undefined
}

export function RutsField<TInput extends RutsFormInput, TValues extends FieldValues>({
  control,
  register,
  listError,
  itemError,
}: RutsFieldProps<TInput, TValues>) {
  const { fields, append, remove } = useFieldArray({ control, name: 'ruts' as ArrayPath<TInput> })
  const canAdd = fields.length < maxRuts
  const emptyRut = { value: '' } as FieldArray<TInput, ArrayPath<TInput>>

  return (
    <fieldset className="sm:col-span-6">
      <legend className="mb-1.5 text-sm font-medium text-slate-700">RUT</legend>
      <p className="mb-3 text-xs text-slate-500">Opcional. Puedes registrar hasta {maxRuts}, cada uno de 9 o 10 dígitos.</p>

      <div className="space-y-3">
        {fields.map((field, index) => (
          <div key={field.id} className="flex items-start gap-2">
            <TextField
              label={`RUT ${index + 1}`}
              className="flex-1 [&>label]:sr-only"
              inputMode="numeric"
              maxLength={maxRutLength}
              error={itemError(index)}
              {...register(`ruts.${index}.value` as Path<TInput>)}
            />
            <Button variant="ghost" className="mt-0.5" onClick={() => remove(index)} aria-label={`Quitar RUT ${index + 1}`}>
              Quitar
            </Button>
          </div>
        ))}
      </div>

      {listError && <p className="mt-1.5 text-xs text-red-600">{listError}</p>}

      <Button variant="secondary" size="sm" className="mt-3" disabled={!canAdd} onClick={() => append(emptyRut, { shouldFocus: true })}>
        + Agregar RUT
      </Button>
    </fieldset>
  )
}

import { z } from 'zod'

export const maxRuts = 10

export interface RutInput {
  value: string
}

export const maxRutLength = 10

const rutPattern = /^[0-9]{9,10}$/

export const rutsSchema = z
  .array(
    z.object({
      value: z
        .string()
        .trim()
        .refine((value) => value === '' || rutPattern.test(value), 'El RUT debe tener 9 o 10 dígitos, sin puntos, espacios ni guiones.'),
    }),
  )
  .max(maxRuts, `Se pueden registrar máximo ${maxRuts} RUT.`)

export function addDuplicatedRutIssues(ruts: RutInput[], ctx: z.RefinementCtx) {
  const seen = new Set<string>()
  ruts.forEach(({ value }, index) => {
    const rut = value.trim().toLowerCase()
    if (rut === '') {
      return
    }
    if (seen.has(rut)) {
      ctx.addIssue({ code: 'custom', path: ['ruts', index, 'value'], message: 'No se puede registrar el mismo RUT más de una vez.' })
    }
    seen.add(rut)
  })
}

export function toRutList(ruts: RutInput[]): string[] {
  return ruts.map(({ value }) => value.trim()).filter((rut) => rut !== '')
}

const rutItemKey = /^ruts\[(\d+)\]$/

export function toRutFieldPath(serverKey: string): `ruts.${number}.value` | undefined {
  const rutItem = rutItemKey.exec(serverKey)
  return rutItem ? `ruts.${Number(rutItem[1])}.value` : undefined
}

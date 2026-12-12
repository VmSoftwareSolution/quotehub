import { z } from 'zod'
import { ccLengthMessage, isValidCcLength, maxCcLength } from '@/shared/lib/identity-document'

const digitsOnly = /^[0-9]+$/

export const userDocumentNumberSchema = z
  .string()
  .trim()
  .min(1, 'La cédula es obligatoria.')
  .max(maxCcLength, ccLengthMessage)
  .regex(digitsOnly, 'Solo números, sin puntos, espacios ni guiones.')
  .refine(isValidCcLength, ccLengthMessage)

export const userFullNameSchema = z.string().trim().min(1, 'El nombre completo es obligatorio.').max(150, 'Máximo 150 caracteres.')

export const userRoleSchema = z.enum(['admin', 'supervisor', 'vendedor'], 'Elige un rol.')

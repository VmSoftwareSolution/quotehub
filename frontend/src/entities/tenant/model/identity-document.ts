export const nitLength = 9

export const minCcLength = 6

export const maxCcLength = 10

export const nitLengthMessage = `El NIT debe tener exactamente ${nitLength} dígitos, sin el dígito de verificación.`

export const ccLengthMessage = `La cédula debe tener entre ${minCcLength} y ${maxCcLength} dígitos.`

export function isValidCcLength(value: string): boolean {
  return value.length >= minCcLength && value.length <= maxCcLength
}

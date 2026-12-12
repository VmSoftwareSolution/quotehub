const weights = [3, 7, 13, 17, 19, 23, 29, 37, 41, 43, 47, 53, 59, 67, 71]

export function isNitCandidate(nit: string): boolean {
  return nit.length > 0 && nit.length <= weights.length && /^[0-9]+$/.test(nit)
}

export function calculateNitVerificationDigit(nit: string): number {
  const sum = [...nit].reverse().reduce((total, digit, position) => total + Number(digit) * weights[position], 0)
  const remainder = sum % 11
  return remainder > 1 ? 11 - remainder : remainder
}

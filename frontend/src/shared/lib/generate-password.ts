const alphabet = 'ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789'
const symbols = '!@#$%*?'

export function generatePassword(length = 14): string {
  const random = crypto.getRandomValues(new Uint32Array(length))
  const chars = Array.from(random, (value) => alphabet[value % alphabet.length])
  chars[random[0] % length] = symbols[random[1] % symbols.length]
  return chars.join('')
}

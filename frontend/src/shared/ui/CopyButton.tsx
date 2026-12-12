import { useState } from 'react'
import { Button } from './Button'

export function CopyButton({ value, label = 'Copiar' }: { value: string; label?: string }) {
  const [copied, setCopied] = useState(false)

  async function copy() {
    await navigator.clipboard.writeText(value)
    setCopied(true)
    setTimeout(() => setCopied(false), 1500)
  }

  return (
    <Button variant="ghost" size="sm" onClick={copy} aria-label={`${label}: ${value}`}>
      {copied ? 'Copiado' : label}
    </Button>
  )
}

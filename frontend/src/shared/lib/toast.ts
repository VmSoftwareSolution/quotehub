export type ToastTone = 'success' | 'error' | 'info'

export interface Toast {
  id: string
  tone: ToastTone
  title: string
  description?: string
}

const durationByTone: Record<ToastTone, number> = { success: 5000, info: 6000, error: 8000 }
const maxVisible = 4

type Listener = () => void

let toasts: readonly Toast[] = []
const listeners = new Set<Listener>()
const timers = new Map<string, ReturnType<typeof setTimeout>>()

function emit() {
  listeners.forEach((listener) => listener())
}

export function dismissToast(id: string) {
  clearTimeout(timers.get(id))
  timers.delete(id)
  toasts = toasts.filter((toast) => toast.id !== id)
  emit()
}

function show(tone: ToastTone, title: string, description?: string) {
  const id = crypto.randomUUID()
  toasts = [...toasts, { id, tone, title, description }].slice(-maxVisible)
  timers.set(id, setTimeout(() => dismissToast(id), durationByTone[tone]))
  emit()
}

export const toast = {
  success: (title: string, description?: string) => show('success', title, description),
  error: (title: string, description?: string) => show('error', title, description),
  info: (title: string, description?: string) => show('info', title, description),
}

export function subscribeToToasts(listener: Listener): () => void {
  listeners.add(listener)
  return () => listeners.delete(listener)
}

export function getToasts(): readonly Toast[] {
  return toasts
}

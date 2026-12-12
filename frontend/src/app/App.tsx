import { QueryProvider } from './providers/QueryProvider'

export function App() {
  return (
    <QueryProvider>
      <main className="min-h-dvh bg-slate-50 p-4 text-slate-900 md:p-8">
        <h1 className="text-2xl font-semibold">QuoteHub</h1>
      </main>
    </QueryProvider>
  )
}

import { useEffect } from 'react'

const appName = 'QuoteHub'

export function useDocumentTitle(title: string | undefined) {
  useEffect(() => {
    document.title = title ? `${title} · ${appName}` : appName
  }, [title])
}

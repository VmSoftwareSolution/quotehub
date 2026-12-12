export interface NavigationState {
  skipUnsavedChangesGuard: true
}

export const leaveWithoutGuard: NavigationState = { skipUnsavedChangesGuard: true }

export function skipsUnsavedChangesGuard(state: unknown): boolean {
  return typeof state === 'object' && state !== null && 'skipUnsavedChangesGuard' in state && state.skipUnsavedChangesGuard === true
}

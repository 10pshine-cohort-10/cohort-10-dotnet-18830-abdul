import { useSyncExternalStore } from 'react'
import { getSessionVersion, subscribe } from '../api/session'

/**
 * Session ka "version": har login, logout, expiry ya doosre tab ki tabdeeli par barhta hai.
 * Isay keys mein shamil karne se purane session ka data foran chhup jata hai aur naya load hota hai.
 */
export function useSessionVersion() {
  return useSyncExternalStore(subscribe, getSessionVersion, getSessionVersion)
}

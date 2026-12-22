import { useContext } from 'react'
import { AuthContext } from './authContext'

/** Kisi bhi component mein: const { user, isAdmin, login, logout } = useAuth() */
export function useAuth() {
  const context = useContext(AuthContext)
  if (!context) {
    throw new Error('useAuth must be used inside <AuthProvider>.')
  }
  return context
}

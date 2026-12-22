import { useCallback, useEffect, useMemo, useState } from 'react'
import * as authApi from '../api/authApi'
import {
  clearSession,
  getEndReason,
  getExpiresAt,
  getSessionVersion,
  getStoredUser,
  saveSession,
  subscribe,
} from '../api/session'
import { AuthContext } from './authContext'

// setTimeout ki sab se bari qeemat (~24.8 din)
const MAX_TIMER_MS = 2_147_483_647

/**
 * Poori app ko batata hai: kaun login hai, Admin hai ya nahi, aur login/register/logout ke functions.
 * Session ki asal maloomat api/session.js mein hai; yeh provider us ki har tabdeeli sunta hai.
 */
export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => getStoredUser())
  const [sessionExpired, setSessionExpired] = useState(false)
  const [expiryCheck, setExpiryCheck] = useState(0) // lambe token ke liye timer dobara lagane ka signal

  // Session kahin se bhi badle (login, logout, 401, doosra tab) to UI foran update ho
  useEffect(
    () =>
      subscribe(() => {
        setUser(getStoredUser())
        setSessionExpired(getEndReason() === 'expired')
      }),
    [],
  )

  // Token ka waqt khatam hote hi khud logout, chahe koi request na ho
  useEffect(() => {
    if (!user) return undefined
    const expiresAt = new Date(getExpiresAt()).getTime()
    if (Number.isNaN(expiresAt)) return undefined

    const delay = Math.min(Math.max(expiresAt - Date.now(), 0), MAX_TIMER_MS)
    const timer = setTimeout(() => {
      if (new Date(getExpiresAt()).getTime() <= Date.now()) clearSession('expired')
      else setExpiryCheck((n) => n + 1) // ~24.8 din se lamba token: agla timer lagao
    }, delay)
    return () => clearTimeout(timer)
  }, [user, expiryCheck])

  /**
   * Jawab aane tak agar session badal chuka ho (doosra login, signup ya logout),
   * to yeh purana jawab naye session ko nahi badalta. Us surat mein null milta hai.
   */
  const startSessionIfCurrent = useCallback(async (request) => {
    const versionAtStart = getSessionVersion()
    const authResponse = await request()
    if (getSessionVersion() !== versionAtStart) return null
    saveSession(authResponse)
    return authResponse.user
  }, [])

  const login = useCallback(
    (email, password) => startSessionIfCurrent(() => authApi.login(email, password)),
    [startSessionIfCurrent],
  )

  const register = useCallback(
    (form) => startSessionIfCurrent(() => authApi.register(form)),
    [startSessionIfCurrent],
  )

  const logout = useCallback(() => {
    clearSession()
  }, [])

  const value = useMemo(
    () => ({
      user,
      isAuthenticated: user !== null,
      isAdmin: user?.role === 'Admin',
      sessionExpired,
      login,
      register,
      logout,
    }),
    [user, sessionExpired, login, register, logout],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

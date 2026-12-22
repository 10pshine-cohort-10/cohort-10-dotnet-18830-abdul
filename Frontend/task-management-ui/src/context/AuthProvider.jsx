import { useCallback, useMemo, useState } from 'react'
import * as authApi from '../api/authApi'
import { clearSession, getStoredUser, saveSession } from '../api/session'
import { AuthContext } from './authContext'

/**
 * Poori app ko batata hai: kaun login hai, Admin hai ya nahi, aur login/register/logout ke functions.
 * Page refresh par bhi login yaad rehta hai (localStorage), jab tak token expire na ho.
 */
export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => getStoredUser())

  const startSession = useCallback((authResponse) => {
    saveSession(authResponse)
    setUser(authResponse.user)
    return authResponse.user
  }, [])

  const login = useCallback(
    async (email, password) => startSession(await authApi.login(email, password)),
    [startSession],
  )

  const register = useCallback(
    async (form) => startSession(await authApi.register(form)),
    [startSession],
  )

  const logout = useCallback(() => {
    clearSession()
    setUser(null)
  }, [])

  const value = useMemo(
    () => ({
      user,
      isAuthenticated: user !== null,
      isAdmin: user?.role === 'Admin',
      login,
      register,
      logout,
    }),
    [user, login, register, logout],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

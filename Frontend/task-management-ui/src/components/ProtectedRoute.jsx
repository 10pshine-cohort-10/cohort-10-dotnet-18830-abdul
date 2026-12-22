import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '../context/useAuth'

/**
 * Sirf login wale user ke liye pages. Login nahi hai to Login page par bhejo,
 * aur yaad rakho ke user kahan jana chahta tha (login ke baad wahin wapas).
 */
export default function ProtectedRoute() {
  const { isAuthenticated, sessionExpired } = useAuth()
  const location = useLocation()

  if (!isAuthenticated) {
    const loginPath = sessionExpired ? '/login?expired=1' : '/login'
    return <Navigate to={loginPath} replace state={{ from: `${location.pathname}${location.search}${location.hash}` }} />
  }

  return <Outlet />
}

import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '../context/useAuth'

/**
 * Sirf login wale user ke liye pages. Login nahi hai to Login page par bhejo,
 * aur yaad rakho ke user kahan jana chahta tha (login ke baad wahin wapas).
 */
export default function ProtectedRoute() {
  const { isAuthenticated } = useAuth()
  const location = useLocation()

  if (!isAuthenticated) {
    return <Navigate to="/login" replace state={{ from: location.pathname }} />
  }

  return <Outlet />
}

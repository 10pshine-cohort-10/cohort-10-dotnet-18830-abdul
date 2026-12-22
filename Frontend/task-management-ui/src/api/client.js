import axios from 'axios'
import { clearSession, getToken } from './session'

/**
 * Saari API calls isi ek axios client se hoti hain.
 * - baseURL: .env.development ki VITE_API_BASE_URL (backend ka address)
 * - Har request ke saath login token "Authorization: Bearer <token>" header mein jata hai
 * - Backend 401 de (token expire / ghalat) to session saaf karke Login page par bhej dete hain
 */
const client = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5154',
  headers: { 'Content-Type': 'application/json' },
  timeout: 15000,
})

client.interceptors.request.use((config) => {
  const token = getToken()
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

client.interceptors.response.use(
  (response) => response,
  (error) => {
    const status = error.response?.status
    const isAuthCall = error.config?.url?.startsWith('/api/auth/')

    // Login/Register ka 401 matlab ghalat password: wo page khud message dikhata hai
    if (status === 401 && !isAuthCall) {
      clearSession()
      if (window.location.pathname !== '/login') {
        window.location.assign('/login?expired=1')
      }
    }
    return Promise.reject(error)
  },
)

export default client

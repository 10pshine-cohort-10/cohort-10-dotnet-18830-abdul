import axios from 'axios'
import { clearSession, getSessionToken, getToken } from './session'

/**
 * Saari API calls isi ek axios client se hoti hain.
 * - baseURL: VITE_API_BASE_URL (backend ka address), warna http://localhost:5154
 * - Har request ke saath login token "Authorization: Bearer <token>" header mein jata hai
 * - Backend 401 de to session sirf tab khatam hota hai jab wohi token abhi bhi mojooda session ka ho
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

function tokenSentWith(config) {
  const header = config?.headers?.Authorization ?? config?.headers?.authorization
  return typeof header === 'string' && header.startsWith('Bearer ') ? header.slice(7) : null
}

client.interceptors.response.use(
  (response) => response,
  (error) => {
    const status = error.response?.status
    const isAuthCall = error.config?.url?.startsWith('/api/auth/')

    // Login/Register ka 401 matlab ghalat password: wo page khud message dikhata hai.
    // Purane session ki request ka 401 naye session ko khatam na kare.
    if (status === 401 && !isAuthCall) {
      const sentToken = tokenSentWith(error.config)
      if (sentToken && sentToken === getSessionToken()) {
        clearSession('expired') // AuthProvider khabar paa kar Login page par bhej deta hai
      }
    }
    return Promise.reject(error)
  },
)

export default client

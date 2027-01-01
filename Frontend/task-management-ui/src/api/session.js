/**
 * Login session ka akela malik (single source of truth).
 *
 * - Session memory mein rehta hai; localStorage sirf page reload ke baad yaad rakhne ke liye hai.
 *   Storage kaam na kare (jaise private mode) tab bhi login chalta rahta hai.
 * - Har tabdeeli (login, logout, expiry, doosre tab ka login/logout) par "version" barhta hai
 *   aur subscribers (AuthProvider) ko khabar di jati hai. Is tarah sidebar, API calls aur
 *   Profile hamesha ek hi session use karte hain.
 */
// Poora session EK record mein: do tabs ki writes mil kar ek account ka token aur doosre ka user na bana dein
const SESSION_KEY = 'tm_session'
const LEGACY_KEYS = ['tm_token', 'tm_expires_at', 'tm_user'] // purana format, ab sirf saaf karte hain

const EMPTY = { token: null, expiresAt: null, user: null }

let current = EMPTY
let version = 0
let endReason = null // 'expired' jab session time khatam hone ki wajah se band hua
const listeners = new Set()

function safeGet(key) {
  try {
    return localStorage.getItem(key)
  } catch {
    return null
  }
}

function safeSet(key, value) {
  try {
    localStorage.setItem(key, value)
  } catch {
    // Storage na mile to session sirf memory mein rahega (is tab ke liye)
  }
}

function safeRemove(key) {
  try {
    localStorage.removeItem(key)
  } catch {
    // ignore
  }
}

function isValidSession(value) {
  return (
    value !== null &&
    typeof value === 'object' &&
    typeof value.token === 'string' &&
    typeof value.expiresAt === 'string' &&
    value.user !== null &&
    typeof value.user === 'object'
  )
}

function readFromStorage() {
  try {
    const parsed = JSON.parse(safeGet(SESSION_KEY) ?? 'null')
    return isValidSession(parsed) ? { token: parsed.token, expiresAt: parsed.expiresAt, user: parsed.user } : EMPTY
  } catch {
    return EMPTY
  }
}

function isExpired(session) {
  if (!session.token || !session.expiresAt) return true
  return new Date(session.expiresAt).getTime() <= Date.now()
}

function commit(next, reason = null) {
  current = next
  endReason = reason
  version += 1
  listeners.forEach((listener) => listener())
}

LEGACY_KEYS.forEach(safeRemove)
current = readFromStorage()

// Doosre tab mein login/logout hua to yeh tab bhi usi session par aa jaye
if (typeof window !== 'undefined') {
  window.addEventListener('storage', (event) => {
    if (event.key === null || event.key === SESSION_KEY) {
      const next = readFromStorage()
      if (next.token !== current.token) commit(next)
    }
  })
}

export function saveSession({ token, expiresAt, user }) {
  safeSet(SESSION_KEY, JSON.stringify({ token, expiresAt, user }))
  commit({ token, expiresAt, user })
}

/** reason: 'expired' do to Login page "session expired" ka message dikhata hai. */
export function clearSession(reason = null) {
  safeRemove(SESSION_KEY)
  commit(EMPTY, reason)
}

/** API calls ke liye token: sirf tab jab expire na hua ho. */
export function getToken() {
  return isExpired(current) ? null : current.token
}

/** Mojooda session ka token (expiry check ke baghair), muqabla karne ke liye. */
export function getSessionToken() {
  return current.token
}

export function getStoredUser() {
  return isExpired(current) ? null : current.user
}

export function getExpiresAt() {
  return current.expiresAt
}

export function getSessionVersion() {
  return version
}

export function getEndReason() {
  return endReason
}

/** Session badle to listener chalta hai. Wapas milne wala function subscription khatam karta hai. */
export function subscribe(listener) {
  listeners.add(listener)
  return () => listeners.delete(listener)
}

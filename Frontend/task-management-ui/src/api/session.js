/**
 * Login session ko browser ke localStorage mein rakhna.
 * Token ke saath us ki expiry bhi save hoti hai; expire ho jaye to session khud khatam.
 */
const TOKEN_KEY = 'tm_token'
const EXPIRES_KEY = 'tm_expires_at'
const USER_KEY = 'tm_user'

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
    // Private mode jaisi jagahon par storage na ho to bhi app chalti rahe
  }
}

function safeRemove(key) {
  try {
    localStorage.removeItem(key)
  } catch {
    // ignore
  }
}

export function saveSession({ token, expiresAt, user }) {
  safeSet(TOKEN_KEY, token)
  safeSet(EXPIRES_KEY, expiresAt)
  safeSet(USER_KEY, JSON.stringify(user))
}

export function clearSession() {
  safeRemove(TOKEN_KEY)
  safeRemove(EXPIRES_KEY)
  safeRemove(USER_KEY)
}

function isExpired() {
  const expiresAt = safeGet(EXPIRES_KEY)
  if (!expiresAt) return true
  return new Date(expiresAt).getTime() <= Date.now()
}

/** Token sirf tab milta hai jab wo expire na hua ho. */
export function getToken() {
  const token = safeGet(TOKEN_KEY)
  if (!token || isExpired()) {
    return null
  }
  return token
}

export function getStoredUser() {
  if (!getToken()) return null
  try {
    return JSON.parse(safeGet(USER_KEY) ?? 'null')
  } catch {
    return null
  }
}

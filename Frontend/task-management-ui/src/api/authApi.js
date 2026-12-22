import client from './client'

/** POST /api/auth/login -> { token, expiresAt, user } */
export async function login(email, password) {
  const { data } = await client.post('/api/auth/login', { email, password })
  return data
}

/** POST /api/auth/register -> { token, expiresAt, user } */
export async function register({ fullName, email, password, confirmPassword }) {
  const { data } = await client.post('/api/auth/register', { fullName, email, password, confirmPassword })
  return data
}

/** GET /api/users/me -> logged-in user ki profile */
export async function getMyProfile() {
  const { data } = await client.get('/api/users/me')
  return data
}

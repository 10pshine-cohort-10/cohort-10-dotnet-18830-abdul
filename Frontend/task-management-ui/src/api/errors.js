/**
 * Backend ke error (ProblemDetails JSON) se user ke liye ek saaf message nikalna.
 * - Validation error (400): { errors: { Email: ["..."], Password: ["..."] } }
 * - Baqi errors: { title, detail }
 */
export function getErrorMessage(error, fallback = 'Something went wrong. Please try again.') {
  if (!error?.response) {
    return 'Cannot reach the server. Make sure the API is running on http://localhost:5154.'
  }

  const data = error.response.data
  if (data?.errors && typeof data.errors === 'object') {
    const messages = Object.values(data.errors).flat()
    if (messages.length > 0) return messages.join(' ')
  }

  return data?.detail || data?.title || fallback
}

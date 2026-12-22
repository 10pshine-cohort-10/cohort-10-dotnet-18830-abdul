import { useState } from 'react'
import { Link, Navigate, useNavigate } from 'react-router-dom'
import { getErrorMessage } from '../api/errors'
import { useAuth } from '../context/useAuth'

const EMPTY_FORM = { fullName: '', email: '', password: '', confirmPassword: '' }
const MAX_PASSWORD_BYTES = 72

/**
 * Browser mein wahi rules check karte hain jo backend (RegisterDto) mein hain,
 * taake user ko foran pata chale. Backend phir bhi khud dobara check karta hai.
 */
function validate(form) {
  const errors = {}
  const name = form.fullName.trim()
  if (name.length < 2 || name.length > 100) errors.fullName = 'Full name must be 2 to 100 characters.'
  if (!/^\S+@\S+\.\S+$/.test(form.email.trim())) errors.email = 'Please enter a valid email address.'

  const bytes = new TextEncoder().encode(form.password).length
  if (form.password.length < 8) errors.password = 'Password must be at least 8 characters.'
  else if (bytes > MAX_PASSWORD_BYTES) errors.password = 'Password is too long (maximum 72 bytes).'
  else if (!/[A-Za-z]/.test(form.password) || !/\d/.test(form.password))
    errors.password = 'Password must contain at least one letter and one number.'

  if (form.confirmPassword !== form.password) errors.confirmPassword = 'Passwords do not match.'
  return errors
}

/** Sign Up screen: naya account (role hamesha "User"), kamyabi par seedha Dashboard. */
export default function SignupPage() {
  const { register, isAuthenticated } = useAuth()
  const navigate = useNavigate()

  const [form, setForm] = useState(EMPTY_FORM)
  const [fieldErrors, setFieldErrors] = useState({})
  const [error, setError] = useState('')
  const [submitting, setSubmitting] = useState(false)

  if (isAuthenticated) {
    return <Navigate to="/dashboard" replace />
  }

  const handleChange = (event) => {
    const { name, value } = event.target
    setForm((current) => ({ ...current, [name]: value }))
  }

  const handleSubmit = async (event) => {
    event.preventDefault()
    setError('')

    const errors = validate(form)
    setFieldErrors(errors)
    if (Object.keys(errors).length > 0) return

    setSubmitting(true)
    try {
      await register({ ...form, fullName: form.fullName.trim(), email: form.email.trim() })
      navigate('/dashboard', { replace: true })
    } catch (err) {
      setError(getErrorMessage(err, 'Registration failed.'))
    } finally {
      setSubmitting(false)
    }
  }

  const field = (name, label, type, autoComplete) => (
    <>
      <label htmlFor={name}>{label}</label>
      <input
        id={name}
        name={name}
        type={type}
        autoComplete={autoComplete}
        value={form[name]}
        onChange={handleChange}
        aria-invalid={Boolean(fieldErrors[name])}
      />
      {fieldErrors[name] && <span className="field-error">{fieldErrors[name]}</span>}
    </>
  )

  return (
    <div className="auth-page">
      <form className="card auth-card" onSubmit={handleSubmit} noValidate>
        <h1>Sign Up</h1>
        <p className="muted">Create an account to start organizing your tasks.</p>

        {error && <div className="alert alert-error" role="alert">{error}</div>}

        {field('fullName', 'Full name', 'text', 'name')}
        {field('email', 'Email', 'email', 'email')}
        {field('password', 'Password', 'password', 'new-password')}
        {field('confirmPassword', 'Confirm password', 'password', 'new-password')}

        <button type="submit" className="btn btn-primary btn-block" disabled={submitting}>
          {submitting ? 'Creating account…' : 'Sign Up'}
        </button>

        <p className="auth-switch">
          Already have an account? <Link to="/login">Log in</Link>
        </p>
      </form>
    </div>
  )
}

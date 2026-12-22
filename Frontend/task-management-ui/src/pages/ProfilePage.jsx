import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { getMyProfile } from '../api/authApi'
import { getErrorMessage } from '../api/errors'
import { useAuth } from '../context/useAuth'

/** User Profile screen: backend se user ki detail (GET /api/users/me) aur Logout button. */
export default function ProfilePage() {
  const { logout } = useAuth()
  const navigate = useNavigate()

  const [profile, setProfile] = useState(null)
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    let ignore = false // page band ho jaye to purana jawab state mein na jaye

    getMyProfile()
      .then((data) => {
        if (!ignore) setProfile(data)
      })
      .catch((err) => {
        if (!ignore) setError(getErrorMessage(err, 'Could not load your profile.'))
      })
      .finally(() => {
        if (!ignore) setLoading(false)
      })

    return () => {
      ignore = true
    }
  }, [])

  const handleLogout = () => {
    logout()
    navigate('/login', { replace: true })
  }

  if (loading) return <p className="muted">Loading profile…</p>
  if (error) return <div className="alert alert-error" role="alert">{error}</div>

  return (
    <section className="card profile-card">
      <h1>My Profile</h1>
      <dl className="profile-details">
        <dt>Full name</dt>
        <dd>{profile.fullName}</dd>
        <dt>Email</dt>
        <dd>{profile.email}</dd>
        <dt>Role</dt>
        <dd>
          <span className={`badge ${profile.role === 'Admin' ? 'badge-admin' : 'badge-user'}`}>{profile.role}</span>
        </dd>
        <dt>Member since</dt>
        <dd>{new Date(profile.createdAt).toLocaleDateString()}</dd>
      </dl>
      <button type="button" className="btn btn-danger" onClick={handleLogout}>
        Logout
      </button>
    </section>
  )
}

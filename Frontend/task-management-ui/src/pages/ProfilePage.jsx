import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { getMyProfile } from '../api/authApi'
import { getErrorMessage } from '../api/errors'
import Avatar from '../components/Avatar'
import Icon from '../components/Icon'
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

  if (loading) return <p className="muted">Loading your profile…</p>
  if (error) return <div className="alert alert-error" role="alert">{error}</div>

  const isAdmin = profile.role === 'Admin'

  const memberSince = new Date(profile.createdAt).toLocaleDateString(undefined, {
    day: 'numeric',
    month: 'long',
    year: 'numeric',
  })

  return (
    <section className="profile">
      <h1 className="page-title">Profile</h1>
      <p className="muted">Your account details.</p>

      <div className="profile-card">
        <header className="profile-header">
          <Avatar name={profile.fullName} size="lg" />
          <div>
            <h2>{profile.fullName}</h2>
            <span className={`role-tag ${isAdmin ? 'role-admin' : 'role-member'}`}>
              {isAdmin ? 'Admin' : 'Member'}
            </span>
          </div>
        </header>

        <dl className="profile-details">
          <div>
            <dt>
              <Icon name="mail" size={16} /> Email
            </dt>
            <dd>{profile.email}</dd>
          </div>
          <div>
            <dt>
              <Icon name="shield" size={16} /> Access
            </dt>
            <dd>{isAdmin ? 'Can see, assign and manage every task' : 'Can see and manage your own tasks'}</dd>
          </div>
          <div>
            <dt>
              <Icon name="calendar" size={16} /> Member since
            </dt>
            <dd>{memberSince}</dd>
          </div>
        </dl>

        <footer className="profile-actions">
          <button type="button" className="btn btn-outline-danger" onClick={handleLogout}>
            <Icon name="logout" size={16} /> Log out
          </button>
        </footer>
      </div>
    </section>
  )
}

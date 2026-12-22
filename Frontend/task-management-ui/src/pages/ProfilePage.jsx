import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { getMyProfile } from '../api/authApi'
import { getSessionToken } from '../api/session'
import { getErrorMessage } from '../api/errors'
import Avatar from '../components/Avatar'
import Icon from '../components/Icon'
import { useAuth } from '../context/useAuth'

/**
 * User Profile screen. Account badle (jaise doosre tab mein naya login) to `key` ki wajah se
 * andar wala hissa naye sire se banta hai, purana data kabhi naye account ke saath nahi dikhta.
 */
export default function ProfilePage() {
  const { user } = useAuth()
  return <ProfileDetails key={user?.id ?? 'signed-out'} />
}

/** Backend se user ki detail (GET /api/users/me) aur Logout button. */
function ProfileDetails() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()

  const [profile, setProfile] = useState(null)
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(true)

  // Session badle (doosre tab mein login, logout, expiry) to profile dobara mangwao
  useEffect(() => {
    if (!user) return undefined
    let ignore = false
    const tokenAtStart = getSessionToken()
    // Jawab tabhi dikhao jab page khula ho aur session wohi ho jis ne request bheji thi
    const stillCurrent = () => !ignore && getSessionToken() === tokenAtStart

    getMyProfile()
      .then((data) => {
        if (stillCurrent()) setProfile(data)
      })
      .catch((err) => {
        if (stillCurrent()) setError(getErrorMessage(err, 'Could not load your profile.'))
      })
      .finally(() => {
        if (stillCurrent()) setLoading(false)
      })

    return () => {
      ignore = true
    }
  }, [user])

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

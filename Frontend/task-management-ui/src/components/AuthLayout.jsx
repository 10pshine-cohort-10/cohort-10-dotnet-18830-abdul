/**
 * Log In / Sign Up ka frame: baayen taraf brand panel (planner jaisi task slips),
 * daayen taraf form. Mobile par sirf form dikhta hai, brand upar chhota sa.
 */
const SAMPLE_SLIPS = [
  { title: 'Review pull request', status: 'Done', tone: 'done' },
  { title: 'Design database schema', status: 'In progress', tone: 'progress' },
  { title: 'Write unit tests', status: 'Pending', tone: 'pending' },
]

export default function AuthLayout({ children }) {
  return (
    <div className="auth-shell">
      <aside className="auth-brand" aria-hidden="true">
        <div className="brand-mark">
          <span className="brand-logo">✓</span>
          Taskboard
        </div>

        <div className="auth-brand-copy">
          <h2>Plan the day. Finish what matters.</h2>
          <p>Assign, prioritize and track every task with your team, from pending to done.</p>
        </div>

        <ul className="slip-stack">
          {SAMPLE_SLIPS.map((slip) => (
            <li key={slip.title} className={`slip slip-${slip.tone}`}>
              <span className="slip-check" />
              <span className="slip-title">{slip.title}</span>
              <span className="slip-status">{slip.status}</span>
            </li>
          ))}
        </ul>

        <div className="slip-progress-bar">
          <span className="slip-progress-fill" />
          <span className="slip-progress-label">1 of 3 done today</span>
        </div>
      </aside>

      <main className="auth-main">
        <div className="brand-mark brand-mark-mobile">
          <span className="brand-logo">✓</span>
          Taskboard
        </div>
        {children}
        <p className="auth-footer">Task Management System, 10Pearls Shine internship project</p>
      </main>
    </div>
  )
}

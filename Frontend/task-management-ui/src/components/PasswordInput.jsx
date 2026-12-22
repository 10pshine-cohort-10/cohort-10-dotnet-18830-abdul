import { useState } from 'react'
import Icon from './Icon'

/** Password field jisme "show / hide" ka button hai. Baaki saare props seedhe <input> ko jaate hain. */
export default function PasswordInput(props) {
  const [visible, setVisible] = useState(false)

  return (
    <div className="input-with-action">
      <input {...props} type={visible ? 'text' : 'password'} />
      <button
        type="button"
        className="input-action"
        onClick={() => setVisible((v) => !v)}
        aria-label={visible ? 'Hide password' : 'Show password'}
        aria-pressed={visible}
      >
        <Icon name={visible ? 'eyeOff' : 'eye'} />
      </button>
    </div>
  )
}

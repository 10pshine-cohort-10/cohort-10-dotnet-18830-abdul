import { useCallback, useEffect, useRef, useState } from 'react'
import { getErrorMessage } from '../api/errors'
import { getSessionToken } from '../api/session'
import { useSessionVersion } from './useSessionVersion'

/**
 * API se data lana, loading aur error ke saath.
 * - `key` badle (jaise filters ya task id) to data dobara aata hai.
 * - Session badle (login, logout, doosre tab mein naya token) to request dobara chalti hai,
 *   aur purane session ka data FORAN chhup jata hai (kabhi naye account ke saath nahi dikhta).
 * - Purani request ka jawab der se aaye to chhod diya jata hai.
 * - keepPrevious: usi session mein filters badalte waqt naya data aane tak purana dikhta rahe.
 */
export function useApiData(load, key, { keepPrevious = false } = {}) {
  const sessionVersion = useSessionVersion()
  const [state, setState] = useState({ requestKey: null, sessionVersion: null, key: null, data: null, error: '' })
  const [reloadCount, setReloadCount] = useState(0)
  const loadRef = useRef(load)
  const requestKey = `${sessionVersion}|${key}#${reloadCount}`

  useEffect(() => {
    loadRef.current = load
  })

  useEffect(() => {
    let ignore = false
    const tokenAtStart = getSessionToken()
    const stillCurrent = () => !ignore && getSessionToken() === tokenAtStart
    const meta = { requestKey, sessionVersion, key }

    loadRef.current()
      .then((data) => {
        if (stillCurrent()) setState({ ...meta, data, error: '' })
      })
      .catch((err) => {
        if (stillCurrent()) setState({ ...meta, data: null, error: getErrorMessage(err) })
      })

    return () => {
      ignore = true
    }
  }, [requestKey, sessionVersion, key])

  const reload = useCallback(() => setReloadCount((n) => n + 1), [])
  const fresh = state.requestKey === requestKey
  const sameSession = state.sessionVersion === sessionVersion
  const retained = sameSession && (keepPrevious || state.key === key)

  return {
    data: fresh || retained ? state.data : null,
    error: fresh ? state.error : '',
    loading: !fresh,
    reload,
  }
}

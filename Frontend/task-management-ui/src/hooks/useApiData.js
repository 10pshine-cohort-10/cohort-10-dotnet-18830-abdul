import { useCallback, useEffect, useRef, useState } from 'react'
import { getErrorMessage } from '../api/errors'
import { getSessionToken } from '../api/session'

/**
 * API se data lana, loading aur error ke saath.
 * - `key` badle (jaise filters ya task id) to data dobara aata hai.
 * - Purani request ka jawab der se aaye, ya is dauran session badal jaye, to wo chhod diya jata hai.
 * - keepPrevious: naya data aane tak purana dikhta rahe (filters badalte waqt list na jhapke).
 */
export function useApiData(load, key, { keepPrevious = false } = {}) {
  const [state, setState] = useState({ key: null, data: null, error: '' })
  const [reloadCount, setReloadCount] = useState(0)
  const loadRef = useRef(load)
  const requestKey = `${key}#${reloadCount}`

  useEffect(() => {
    loadRef.current = load
  })

  useEffect(() => {
    let ignore = false
    const tokenAtStart = getSessionToken()
    const stillCurrent = () => !ignore && getSessionToken() === tokenAtStart

    loadRef.current()
      .then((data) => {
        if (stillCurrent()) setState({ key: requestKey, data, error: '' })
      })
      .catch((err) => {
        if (stillCurrent()) setState({ key: requestKey, data: null, error: getErrorMessage(err) })
      })

    return () => {
      ignore = true
    }
  }, [requestKey])

  const reload = useCallback(() => setReloadCount((n) => n + 1), [])
  const fresh = state.key === requestKey
  const sameKey = state.key?.startsWith(`${key}#`)

  return {
    data: fresh || keepPrevious || sameKey ? state.data : null,
    error: fresh ? state.error : '',
    loading: !fresh,
    reload,
  }
}

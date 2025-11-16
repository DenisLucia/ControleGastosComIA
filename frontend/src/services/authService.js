/**
 * authService - gerencia token JWT no frontend e fornece utilitários para autenticação.
 *
 * Observações de segurança: idealmente o token deve ser armazenado em cookie HttpOnly definido pelo backend.
 * Aqui usamos sessionStorage por simplicidade; em produção prefira cookie seguro HttpOnly.
 */

const TOKEN_KEY = 'controlegastos_token'

/**
 * Salva token (sessionStorage)
 * @param {string} token
 */
export function saveToken(token) {
  if (!token) return
  sessionStorage.setItem(TOKEN_KEY, token)
}

/**
 * Recupera token
 * @returns {string|null}
 */
export function getToken() {
  return sessionStorage.getItem(TOKEN_KEY)
}

/**
 * Remove token (logout local)
 */
export function clearToken() {
  sessionStorage.removeItem(TOKEN_KEY)
}

/**
 * Indica se o usuário está autenticado (token presente)
 * @returns {boolean}
 */
export function isAuthenticated() {
  return !!getToken()
}

/**
 * Extrai o userId (sub) do token JWT, se presente.
 * @returns {string|null}
 */
export function getUserId() {
  const token = getToken()
  if (!token) return null
  try {
    const parts = token.split('.')
    if (parts.length < 2) return null
    const payload = JSON.parse(atob(parts[1].replace(/-/g, '+').replace(/_/g, '/')))
    return payload.sub || payload.userId || null
  } catch (e) {
    return null
  }
}

/**
 * Abre o popup de login com Google e resolve com o token JWT retornado pelo backend.
 * @returns {Promise<string>} token
 */
export function loginWithGooglePopup() {
  return new Promise((resolve, reject) => {
    const width = 600
    const height = 700
    const left = window.screenX + (window.innerWidth - width) / 2
    const top = window.screenY + (window.innerHeight - height) / 2

    const url = (import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000') + '/api/auth/google-login'
    const popup = window.open(url, 'google-login', `width=${width},height=${height},left=${left},top=${top}`)
    if (!popup) return reject(new Error('Popup blocked'))

    function handler(event) {
      // Aceitamos messages do mesmo host ou de '*', mas você pode restringir pelo origin
      try {
        const { data } = event
        if (!data || data.type !== 'google_auth') return
        window.removeEventListener('message', handler)
        try { popup.close() } catch (e) {}
        resolve(data.token)
      } catch (e) {
        window.removeEventListener('message', handler)
        try { popup.close() } catch (e) {}
        reject(e)
      }
    }

    window.addEventListener('message', handler)

    // Timeout para não ficar esperando indefinidamente
    const timeout = setTimeout(() => {
      window.removeEventListener('message', handler)
      try { popup.close() } catch (e) {}
      reject(new Error('Login timeout'))
    }, 2 * 60 * 1000) // 2 minutos

    // limpar timeout quando promise resolver
    const originalResolve = resolve
    resolve = (val) => { clearTimeout(timeout); originalResolve(val) }
    const originalReject = reject
    reject = (err) => { clearTimeout(timeout); originalReject(err) }
  })
}

export default {
  saveToken,
  getToken,
  clearToken,
  isAuthenticated,
  getUserId,
  loginWithGooglePopup
}

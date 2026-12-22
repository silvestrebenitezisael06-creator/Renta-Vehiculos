import axios from 'axios'

// withCredentials: el navegador envía la cookie HttpOnly automáticamente.
const http = axios.create({
  baseURL: '/api',
  withCredentials: true,
  headers: { 'Content-Type': 'application/json' }
})

// Si la API responde 401 (sesión vencida), se limpia la sesión y se manda al login.
export function setupInterceptors(onUnauthorized) {
  http.interceptors.response.use(
    (res) => res,
    (error) => {
      const url = error.config?.url ?? ''
      const esLogin = url.includes('/auth/login')
      const esMe = url.includes('/auth/me')
      if (error.response?.status === 401 && !esLogin && !esMe) onUnauthorized()
      return Promise.reject(error)
    }
  )
}

export default http

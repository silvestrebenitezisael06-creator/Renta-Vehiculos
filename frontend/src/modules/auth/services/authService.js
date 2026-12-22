import http from '@/api/http'

export const authService = {
  login: (email, password) => http.post('/auth/login', { email, password }).then((r) => r.data),
  logout: () => http.post('/auth/logout'),
  me: () => http.get('/auth/me').then((r) => r.data)
}

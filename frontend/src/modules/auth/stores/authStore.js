import { defineStore } from 'pinia'
import { authService } from '../services/authService'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    user: null,
    initialized: false // ¿ya preguntamos al backend si hay sesión?
  }),
  getters: {
    isAuthenticated: (s) => !!s.user,
    isAdmin: (s) => s.user?.rol === 'Admin'
  },
  actions: {
    async login(email, password) {
      this.user = await authService.login(email, password)
    },
    async fetchMe() {
      try {
        this.user = await authService.me()
      } catch {
        this.user = null
      } finally {
        this.initialized = true
      }
    },
    async logout() {
      try {
        await authService.logout()
      } finally {
        this.user = null
      }
    }
  }
})

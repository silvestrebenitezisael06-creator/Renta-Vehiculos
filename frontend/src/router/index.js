import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/modules/auth/stores/authStore'
import { setupInterceptors } from '@/api/http'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/login',
      name: 'login',
      component: () => import('@/modules/auth/views/LoginView.vue'),
      meta: { guestOnly: true }
    },
    {
      // Todas las rutas hijas comparten el layout y requieren sesión
      path: '/',
      component: () => import('@/layouts/AppLayout.vue'),
      meta: { requiresAuth: true },
      children: [
        { path: '', redirect: { name: 'dashboard' } },
        { path: 'dashboard', name: 'dashboard', component: () => import('@/modules/dashboard/views/DashboardView.vue') },
        { path: 'categorias', name: 'categorias', component: () => import('@/modules/categorias/views/CategoriasView.vue') },
        { path: 'vehiculos', name: 'vehiculos', component: () => import('@/modules/vehiculos/views/VehiculosView.vue') },
        { path: 'clientes', name: 'clientes', component: () => import('@/modules/clientes/views/ClientesView.vue') },
        { path: 'reservas', name: 'reservas', component: () => import('@/modules/reservas/views/ReservasView.vue') }
      ]
    },
    { path: '/:pathMatch(.*)*', redirect: { name: 'dashboard' } }
  ]
})

// Guard global: protege las rutas que requieren autenticación
router.beforeEach(async (to) => {
  const auth = useAuthStore()
  if (!auth.initialized) await auth.fetchMe() // restaura la sesión al recargar la página

  if (to.matched.some((r) => r.meta.requiresAuth) && !auth.isAuthenticated) {
    return { name: 'login', query: { redirect: to.fullPath } }
  }
  if (to.meta.guestOnly && auth.isAuthenticated) {
    return { name: 'dashboard' }
  }
})

setupInterceptors(() => {
  const auth = useAuthStore()
  auth.user = null
  router.push({ name: 'login' })
})

export default router

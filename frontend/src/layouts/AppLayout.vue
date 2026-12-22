<script setup>
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/modules/auth/stores/authStore'

const auth = useAuthStore()
const router = useRouter()

const enlaces = [
  { nombre: 'dashboard', texto: '🏠 Inicio' },
  { nombre: 'reservas', texto: '📅 Reservas' },
  { nombre: 'vehiculos', texto: '🚗 Vehículos' },
  { nombre: 'categorias', texto: '🏷️ Categorías' },
  { nombre: 'clientes', texto: '👤 Clientes' }
]

async function cerrarSesion() {
  await auth.logout()
  router.push({ name: 'login' })
}
</script>

<template>
  <div class="layout">
    <aside class="sidebar">
      <div class="brand">🚗 RentaCar</div>
      <nav>
        <RouterLink v-for="e in enlaces" :key="e.nombre" :to="{ name: e.nombre }">{{ e.texto }}</RouterLink>
      </nav>
      <div class="user-box">
        <strong>{{ auth.user?.nombreCompleto }}</strong>
        <small>{{ auth.user?.rol }}</small>
        <button class="btn btn-light btn-sm" @click="cerrarSesion">Cerrar sesión</button>
      </div>
    </aside>
    <main class="content">
      <RouterView />
    </main>
  </div>
</template>

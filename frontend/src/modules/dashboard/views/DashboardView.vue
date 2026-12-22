<script setup>
import { onMounted, ref } from 'vue'
import { useAuthStore } from '@/modules/auth/stores/authStore'
import { categoriasService } from '@/modules/categorias/services/categoriasService'
import { vehiculosService } from '@/modules/vehiculos/services/vehiculosService'
import { clientesService } from '@/modules/clientes/services/clientesService'
import { reservasService } from '@/modules/reservas/services/reservasService'

const auth = useAuthStore()
const resumen = ref({ categorias: 0, vehiculos: 0, disponibles: 0, clientes: 0, reservasActivas: 0 })

onMounted(async () => {
  try {
    const [cat, veh, cli, res] = await Promise.all([
      categoriasService.listar(), vehiculosService.listar(), clientesService.listar(), reservasService.listar()
    ])
    resumen.value = {
      categorias: cat.length,
      vehiculos: veh.length,
      disponibles: veh.filter((v) => v.estado === 'Disponible').length,
      clientes: cli.length,
      reservasActivas: res.filter((r) => r.estado === 'Activa').length
    }
  } catch {
    /* el interceptor ya maneja la sesión vencida */
  }
})
</script>

<template>
  <h1>Bienvenido, {{ auth.user?.nombreCompleto }}</h1>
  <p class="subtitle">Resumen general del sistema de alquiler de vehículos.</p>

  <section class="stats">
    <article class="stat"><span>{{ resumen.vehiculos }}</span>Vehículos</article>
    <article class="stat"><span>{{ resumen.disponibles }}</span>Disponibles</article>
    <article class="stat"><span>{{ resumen.categorias }}</span>Categorías</article>
    <article class="stat"><span>{{ resumen.clientes }}</span>Clientes</article>
    <article class="stat"><span>{{ resumen.reservasActivas }}</span>Reservas activas</article>
  </section>
</template>

<script setup>
import { computed, onMounted, ref } from 'vue'
import BaseModal from '@/shared/components/BaseModal.vue'
import ConfirmModal from '@/shared/components/ConfirmModal.vue'
import ErrorList from '@/shared/components/ErrorList.vue'
import { useCrud } from '@/shared/composables/useCrud'
import { fecha, moneda, soloFecha } from '@/shared/utils/formato'
import { useAuthStore } from '@/modules/auth/stores/authStore'
import { clientesService } from '@/modules/clientes/services/clientesService'
import { vehiculosService } from '@/modules/vehiculos/services/vehiculosService'
import { reservasService } from '../services/reservasService'

const auth = useAuthStore()
const clientes = ref([])
const vehiculos = ref([])

const { items, cargando, errorLista, modalAbierto, editandoId, form, errores, guardando,
  aEliminar, errorEliminar, mensaje, cargar, nuevo, editar, guardar, pedirEliminar, confirmarEliminar } =
  useCrud(reservasService, { clienteId: 0, vehiculoId: 0, fechaInicio: '', fechaFin: '', estado: 'Activa' })

// Total estimado mostrado en el formulario mientras el usuario elige vehículo y fechas
const totalEstimado = computed(() => {
  const v = vehiculos.value.find((x) => x.id === form.value.vehiculoId)
  if (!v || !form.value.fechaInicio || !form.value.fechaFin) return null
  const dias = Math.round((new Date(form.value.fechaFin) - new Date(form.value.fechaInicio)) / 86400000)
  return dias > 0 ? { dias, total: dias * v.precioPorDia } : null
})

const preparar = (f) => ({
  clienteId: Number(f.clienteId) || 0,
  vehiculoId: Number(f.vehiculoId) || 0,
  fechaInicio: f.fechaInicio ? `${f.fechaInicio}T00:00:00` : null,
  fechaFin: f.fechaFin ? `${f.fechaFin}T00:00:00` : null,
  estado: f.estado
})

const ajustarEdicion = (f) => ({ ...f, fechaInicio: soloFecha(f.fechaInicio), fechaFin: soloFecha(f.fechaFin) })

onMounted(async () => {
  await cargar()
  try {
    ;[clientes.value, vehiculos.value] = await Promise.all([clientesService.listar(), vehiculosService.listar()])
  } catch { /* se muestra en la lista */ }
})
</script>

<template>
  <div class="page-header">
    <div><h1>Reservas</h1><p class="subtitle">Alquileres de vehículos por cliente y fechas.</p></div>
    <button class="btn btn-primary" @click="nuevo">+ Nueva reserva</button>
  </div>

  <p v-if="mensaje" class="success">{{ mensaje }}</p>
  <p v-if="errorLista" class="error">{{ errorLista }}</p>

  <div class="table-wrap">
    <table>
      <thead>
        <tr><th>Cliente</th><th>Vehículo</th><th>Desde</th><th>Hasta</th><th>Días</th><th>Total</th><th>Estado</th><th class="acciones">Acciones</th></tr>
      </thead>
      <tbody>
        <tr v-if="cargando"><td colspan="8" class="vacio">Cargando...</td></tr>
        <tr v-else-if="!items.length"><td colspan="8" class="vacio">No hay reservas registradas.</td></tr>
        <tr v-for="r in items" :key="r.id">
          <td>{{ r.cliente }}</td>
          <td>{{ r.vehiculo }}</td>
          <td>{{ fecha(r.fechaInicio) }}</td>
          <td>{{ fecha(r.fechaFin) }}</td>
          <td>{{ r.dias }}</td>
          <td>{{ moneda(r.total) }}</td>
          <td>
            <span class="badge" :class="{ ok: r.estado === 'Activa', info: r.estado === 'Finalizada', warn: r.estado === 'Cancelada' }">{{ r.estado }}</span>
          </td>
          <td class="acciones">
            <button class="btn btn-light btn-sm" :disabled="r.estado !== 'Activa'" @click="editar(r, ajustarEdicion)">Editar</button>
            <button v-if="auth.isAdmin" class="btn btn-danger btn-sm" @click="pedirEliminar(r)">Eliminar</button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>

  <BaseModal v-if="modalAbierto" :titulo="editandoId ? 'Editar reserva' : 'Nueva reserva'" @cerrar="modalAbierto = false">
    <form @submit.prevent="guardar(preparar)">
      <div class="form-grid">
        <div class="full">
          <label>Cliente</label>
          <select v-model.number="form.clienteId">
            <option :value="0" disabled>Seleccione...</option>
            <option v-for="c in clientes" :key="c.id" :value="c.id">{{ c.nombreCompleto }} — {{ c.cedula }}</option>
          </select>
        </div>
        <div class="full">
          <label>Vehículo</label>
          <select v-model.number="form.vehiculoId">
            <option :value="0" disabled>Seleccione...</option>
            <option v-for="v in vehiculos" :key="v.id" :value="v.id" :disabled="v.estado !== 'Disponible'">
              {{ v.marca }} {{ v.modelo }} ({{ v.placa }}) — {{ moneda(v.precioPorDia) }}/día{{ v.estado !== 'Disponible' ? ' · ' + v.estado : '' }}
            </option>
          </select>
        </div>
        <div><label>Fecha de inicio</label><input v-model="form.fechaInicio" type="date" /></div>
        <div><label>Fecha de fin</label><input v-model="form.fechaFin" type="date" /></div>
        <div v-if="editandoId" class="full">
          <label>Estado</label>
          <select v-model="form.estado">
            <option>Activa</option>
            <option>Finalizada</option>
            <option>Cancelada</option>
          </select>
        </div>
      </div>
      <p v-if="totalEstimado" class="info-box">{{ totalEstimado.dias }} día(s) · Total estimado: <strong>{{ moneda(totalEstimado.total) }}</strong></p>
      <ErrorList :errores="errores" />
      <footer class="modal-footer">
        <button type="button" class="btn btn-light" @click="modalAbierto = false">Cancelar</button>
        <button type="submit" class="btn btn-primary" :disabled="guardando">{{ guardando ? 'Guardando...' : 'Guardar' }}</button>
      </footer>
    </form>
  </BaseModal>

  <ConfirmModal v-if="aEliminar" :mensaje="`¿Eliminar la reserva de ${aEliminar.cliente}?`"
    :error="errorEliminar" @confirmar="confirmarEliminar" @cancelar="aEliminar = null" />
</template>

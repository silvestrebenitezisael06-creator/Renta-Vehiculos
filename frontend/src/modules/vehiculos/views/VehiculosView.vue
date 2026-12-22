<script setup>
import { onMounted, ref } from 'vue'
import BaseModal from '@/shared/components/BaseModal.vue'
import ConfirmModal from '@/shared/components/ConfirmModal.vue'
import ErrorList from '@/shared/components/ErrorList.vue'
import { useCrud } from '@/shared/composables/useCrud'
import { moneda } from '@/shared/utils/formato'
import { useAuthStore } from '@/modules/auth/stores/authStore'
import { categoriasService } from '@/modules/categorias/services/categoriasService'
import { vehiculosService } from '../services/vehiculosService'

const auth = useAuthStore()
const categorias = ref([])
const { items, cargando, errorLista, modalAbierto, editandoId, form, errores, guardando,
  aEliminar, errorEliminar, mensaje, cargar, nuevo, editar, guardar, pedirEliminar, confirmarEliminar } =
  useCrud(vehiculosService, {
    marca: '', modelo: '', anio: new Date().getFullYear(), placa: '', color: '',
    precioPorDia: null, estado: 'Disponible', categoriaId: 0
  })

const preparar = (f) => ({
  ...f,
  anio: Number(f.anio) || 0,
  precioPorDia: Number(f.precioPorDia) || 0,
  categoriaId: Number(f.categoriaId) || 0
})

onMounted(async () => {
  await cargar()
  try { categorias.value = await categoriasService.listar() } catch { /* se muestra en la lista */ }
})
</script>

<template>
  <div class="page-header">
    <div><h1>Vehículos</h1><p class="subtitle">Flota disponible para alquiler.</p></div>
    <button class="btn btn-primary" @click="nuevo">+ Nuevo vehículo</button>
  </div>

  <p v-if="mensaje" class="success">{{ mensaje }}</p>
  <p v-if="errorLista" class="error">{{ errorLista }}</p>

  <div class="table-wrap">
    <table>
      <thead>
        <tr><th>Vehículo</th><th>Año</th><th>Placa</th><th>Color</th><th>Categoría</th><th>Precio/día</th><th>Estado</th><th class="acciones">Acciones</th></tr>
      </thead>
      <tbody>
        <tr v-if="cargando"><td colspan="8" class="vacio">Cargando...</td></tr>
        <tr v-else-if="!items.length"><td colspan="8" class="vacio">No hay vehículos registrados.</td></tr>
        <tr v-for="v in items" :key="v.id">
          <td>{{ v.marca }} {{ v.modelo }}</td>
          <td>{{ v.anio }}</td>
          <td>{{ v.placa }}</td>
          <td>{{ v.color }}</td>
          <td>{{ v.categoria }}</td>
          <td>{{ moneda(v.precioPorDia) }}</td>
          <td><span class="badge" :class="v.estado === 'Disponible' ? 'ok' : 'warn'">{{ v.estado }}</span></td>
          <td class="acciones">
            <button class="btn btn-light btn-sm" @click="editar(v)">Editar</button>
            <button v-if="auth.isAdmin" class="btn btn-danger btn-sm" @click="pedirEliminar(v)">Eliminar</button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>

  <BaseModal v-if="modalAbierto" :titulo="editandoId ? 'Editar vehículo' : 'Nuevo vehículo'" @cerrar="modalAbierto = false">
    <form @submit.prevent="guardar(preparar)">
      <div class="form-grid">
        <div><label>Marca</label><input v-model="form.marca" maxlength="50" /></div>
        <div><label>Modelo</label><input v-model="form.modelo" maxlength="50" /></div>
        <div><label>Año</label><input v-model="form.anio" type="number" min="1990" /></div>
        <div><label>Placa</label><input v-model="form.placa" maxlength="15" /></div>
        <div><label>Color</label><input v-model="form.color" maxlength="30" /></div>
        <div><label>Precio por día (RD$)</label><input v-model="form.precioPorDia" type="number" min="0" step="0.01" /></div>
        <div>
          <label>Categoría</label>
          <select v-model.number="form.categoriaId">
            <option :value="0" disabled>Seleccione...</option>
            <option v-for="c in categorias" :key="c.id" :value="c.id">{{ c.nombre }}</option>
          </select>
        </div>
        <div>
          <label>Estado</label>
          <select v-model="form.estado">
            <option>Disponible</option>
            <option>Mantenimiento</option>
          </select>
        </div>
      </div>
      <ErrorList :errores="errores" />
      <footer class="modal-footer">
        <button type="button" class="btn btn-light" @click="modalAbierto = false">Cancelar</button>
        <button type="submit" class="btn btn-primary" :disabled="guardando">{{ guardando ? 'Guardando...' : 'Guardar' }}</button>
      </footer>
    </form>
  </BaseModal>

  <ConfirmModal v-if="aEliminar" :mensaje="`¿Eliminar el vehículo ${aEliminar.marca} ${aEliminar.modelo} (${aEliminar.placa})?`"
    :error="errorEliminar" @confirmar="confirmarEliminar" @cancelar="aEliminar = null" />
</template>

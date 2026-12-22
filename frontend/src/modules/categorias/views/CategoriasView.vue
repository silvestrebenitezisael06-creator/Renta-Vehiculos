<script setup>
import { onMounted } from 'vue'
import BaseModal from '@/shared/components/BaseModal.vue'
import ConfirmModal from '@/shared/components/ConfirmModal.vue'
import ErrorList from '@/shared/components/ErrorList.vue'
import { useCrud } from '@/shared/composables/useCrud'
import { useAuthStore } from '@/modules/auth/stores/authStore'
import { categoriasService } from '../services/categoriasService'

const auth = useAuthStore()
const { items, cargando, errorLista, modalAbierto, editandoId, form, errores, guardando,
  aEliminar, errorEliminar, mensaje, cargar, nuevo, editar, guardar, pedirEliminar, confirmarEliminar } =
  useCrud(categoriasService, { nombre: '', descripcion: '' })

onMounted(cargar)
</script>

<template>
  <div class="page-header">
    <div><h1>Categorías</h1><p class="subtitle">Clasificación de los vehículos de la flota.</p></div>
    <button class="btn btn-primary" @click="nuevo">+ Nueva categoría</button>
  </div>

  <p v-if="mensaje" class="success">{{ mensaje }}</p>
  <p v-if="errorLista" class="error">{{ errorLista }}</p>

  <div class="table-wrap">
    <table>
      <thead><tr><th>Nombre</th><th>Descripción</th><th>Vehículos</th><th class="acciones">Acciones</th></tr></thead>
      <tbody>
        <tr v-if="cargando"><td colspan="4" class="vacio">Cargando...</td></tr>
        <tr v-else-if="!items.length"><td colspan="4" class="vacio">No hay categorías registradas.</td></tr>
        <tr v-for="c in items" :key="c.id">
          <td>{{ c.nombre }}</td>
          <td>{{ c.descripcion }}</td>
          <td>{{ c.totalVehiculos }}</td>
          <td class="acciones">
            <button class="btn btn-light btn-sm" @click="editar(c)">Editar</button>
            <button v-if="auth.isAdmin" class="btn btn-danger btn-sm" @click="pedirEliminar(c)">Eliminar</button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>

  <BaseModal v-if="modalAbierto" :titulo="editandoId ? 'Editar categoría' : 'Nueva categoría'" @cerrar="modalAbierto = false">
    <form @submit.prevent="guardar()">
      <label>Nombre</label>
      <input v-model="form.nombre" maxlength="60" />
      <label>Descripción</label>
      <textarea v-model="form.descripcion" rows="3" maxlength="250"></textarea>
      <ErrorList :errores="errores" />
      <footer class="modal-footer">
        <button type="button" class="btn btn-light" @click="modalAbierto = false">Cancelar</button>
        <button type="submit" class="btn btn-primary" :disabled="guardando">{{ guardando ? 'Guardando...' : 'Guardar' }}</button>
      </footer>
    </form>
  </BaseModal>

  <ConfirmModal v-if="aEliminar" :mensaje="`¿Eliminar la categoría «${aEliminar.nombre}»?`" :error="errorEliminar"
    @confirmar="confirmarEliminar" @cancelar="aEliminar = null" />
</template>

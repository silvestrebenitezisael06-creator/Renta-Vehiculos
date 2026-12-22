<script setup>
import { onMounted } from 'vue'
import BaseModal from '@/shared/components/BaseModal.vue'
import ConfirmModal from '@/shared/components/ConfirmModal.vue'
import ErrorList from '@/shared/components/ErrorList.vue'
import { useCrud } from '@/shared/composables/useCrud'
import { useAuthStore } from '@/modules/auth/stores/authStore'
import { clientesService } from '../services/clientesService'

const auth = useAuthStore()
const { items, cargando, errorLista, modalAbierto, editandoId, form, errores, guardando,
  aEliminar, errorEliminar, mensaje, cargar, nuevo, editar, guardar, pedirEliminar, confirmarEliminar } =
  useCrud(clientesService, { nombreCompleto: '', cedula: '', telefono: '', email: '', licenciaConducir: '' })

onMounted(cargar)
</script>

<template>
  <div class="page-header">
    <div><h1>Clientes</h1><p class="subtitle">Personas que alquilan vehículos.</p></div>
    <button class="btn btn-primary" @click="nuevo">+ Nuevo cliente</button>
  </div>

  <p v-if="mensaje" class="success">{{ mensaje }}</p>
  <p v-if="errorLista" class="error">{{ errorLista }}</p>

  <div class="table-wrap">
    <table>
      <thead><tr><th>Nombre</th><th>Cédula</th><th>Teléfono</th><th>Correo</th><th>Licencia</th><th class="acciones">Acciones</th></tr></thead>
      <tbody>
        <tr v-if="cargando"><td colspan="6" class="vacio">Cargando...</td></tr>
        <tr v-else-if="!items.length"><td colspan="6" class="vacio">No hay clientes registrados.</td></tr>
        <tr v-for="c in items" :key="c.id">
          <td>{{ c.nombreCompleto }}</td>
          <td>{{ c.cedula }}</td>
          <td>{{ c.telefono }}</td>
          <td>{{ c.email }}</td>
          <td>{{ c.licenciaConducir }}</td>
          <td class="acciones">
            <button class="btn btn-light btn-sm" @click="editar(c)">Editar</button>
            <button v-if="auth.isAdmin" class="btn btn-danger btn-sm" @click="pedirEliminar(c)">Eliminar</button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>

  <BaseModal v-if="modalAbierto" :titulo="editandoId ? 'Editar cliente' : 'Nuevo cliente'" @cerrar="modalAbierto = false">
    <form @submit.prevent="guardar()">
      <div class="form-grid">
        <div class="full"><label>Nombre completo</label><input v-model="form.nombreCompleto" maxlength="120" /></div>
        <div><label>Cédula</label><input v-model="form.cedula" placeholder="000-0000000-0" maxlength="13" /></div>
        <div><label>Teléfono</label><input v-model="form.telefono" placeholder="809-555-0000" /></div>
        <div><label>Correo</label><input v-model="form.email" type="email" /></div>
        <div><label>Licencia de conducir</label><input v-model="form.licenciaConducir" maxlength="30" /></div>
      </div>
      <ErrorList :errores="errores" />
      <footer class="modal-footer">
        <button type="button" class="btn btn-light" @click="modalAbierto = false">Cancelar</button>
        <button type="submit" class="btn btn-primary" :disabled="guardando">{{ guardando ? 'Guardando...' : 'Guardar' }}</button>
      </footer>
    </form>
  </BaseModal>

  <ConfirmModal v-if="aEliminar" :mensaje="`¿Eliminar al cliente ${aEliminar.nombreCompleto}?`"
    :error="errorEliminar" @confirmar="confirmarEliminar" @cancelar="aEliminar = null" />
</template>

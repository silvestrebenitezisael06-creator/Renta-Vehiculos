<script setup>
defineProps({
  titulo: { type: String, default: 'Confirmar eliminación' },
  mensaje: { type: String, required: true },
  error: { type: String, default: '' }
})
const emit = defineEmits(['confirmar', 'cancelar'])
</script>

<template>
  <div class="modal-backdrop" @click.self="emit('cancelar')">
    <div class="modal modal-sm" role="alertdialog" aria-modal="true">
      <header class="modal-header"><h3>{{ titulo }}</h3></header>
      <p>{{ mensaje }}</p>
      <p v-if="error" class="error">{{ error }}</p>
      <footer class="modal-footer">
        <button type="button" class="btn btn-light" @click="emit('cancelar')">Cancelar</button>
        <button type="button" class="btn btn-danger" @click="emit('confirmar')">Eliminar</button>
      </footer>
    </div>
  </div>
</template>

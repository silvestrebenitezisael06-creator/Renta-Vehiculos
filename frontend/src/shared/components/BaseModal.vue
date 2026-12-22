<script setup>
defineProps({ titulo: { type: String, required: true } })
const emit = defineEmits(['cerrar'])
</script>

<template>
  <div class="modal-backdrop" @click.self="emit('cerrar')">
    <div class="modal" role="dialog" aria-modal="true">
      <header class="modal-header">
        <h3>{{ titulo }}</h3>
        <button type="button" class="icon-btn" aria-label="Cerrar" @click="emit('cerrar')">✕</button>
      </header>
      <slot />
    </div>
  </div>
</template>

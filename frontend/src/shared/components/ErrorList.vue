<script setup>
defineProps({ errores: { type: Array, default: () => [] } })
</script>

<template>
  <ul v-if="errores.length" class="error error-list">
    <li v-for="(e, i) in errores" :key="i">{{ e }}</li>
  </ul>
</template>

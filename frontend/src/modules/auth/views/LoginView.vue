<script setup>
import { ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '../stores/authStore'

const auth = useAuthStore()
const router = useRouter()
const route = useRoute()

const email = ref('')
const password = ref('')
const error = ref('')
const loading = ref(false)

async function onSubmit() {
  error.value = ''
  if (!email.value || !password.value) {
    error.value = 'Completa el correo y la contraseña.'
    return
  }
  loading.value = true
  try {
    await auth.login(email.value, password.value)
    router.push(route.query.redirect || { name: 'dashboard' })
  } catch (e) {
    error.value = e.response?.data?.mensaje ?? 'No se pudo iniciar sesión. Intenta de nuevo.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <main class="login-page">
    <form class="card" @submit.prevent="onSubmit" novalidate>
      <h1>🚗 RentaCar</h1>
      <p class="subtitle">Inicia sesión para continuar</p>

      <label for="email">Correo electrónico</label>
      <input id="email" v-model="email" type="email" placeholder="admin@rentacar.com" autocomplete="username" />

      <label for="password">Contraseña</label>
      <input id="password" v-model="password" type="password" placeholder="••••••••" autocomplete="current-password" />

      <p v-if="error" class="error">{{ error }}</p>

      <button type="submit" class="btn btn-primary btn-block" :disabled="loading">
        {{ loading ? 'Ingresando...' : 'Iniciar sesión' }}
      </button>
    </form>
  </main>
</template>

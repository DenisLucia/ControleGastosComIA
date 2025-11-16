<template>
  <div>
    <h2>Login</h2>
    <form @submit.prevent="onSubmit">
      <div>
        <label>Email</label>
        <input v-model="form.email" type="email" required />
      </div>
      <div>
        <label>Senha</label>
        <input v-model="form.password" type="password" required />
      </div>
      <button type="submit">Entrar</button>
    </form>

    <hr />
    <button @click="loginWithGoogle">Entrar com Google</button>
  </div>
</template>

<script>
import { ref } from 'vue'
import authService from '../services/authService'
import { saveToken } from '../services/authService'
import axios from 'axios'

export default {
  name: 'Login',
  setup() {
    const form = ref({ email: '', password: '' })

    async function onSubmit() {
      try {
        const base = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
        const resp = await axios.post(`${base}/api/auth/login`, form.value)
        const token = resp.data?.token
        if (token) {
          saveToken(token)
          window.location.href = '/' // redireciona para home
        }
      } catch (err) {
        console.error('Login falhou', err)
        alert('Falha no login')
      }
    }

    async function loginWithGoogle() {
      try {
        const token = await authService.loginWithGooglePopup()
        if (token) {
          saveToken(token)
          window.location.href = '/'
        }
      } catch (err) {
        console.error('Google login falhou', err)
        alert('Falha no login com Google')
      }
    }

    return { form, onSubmit, loginWithGoogle }
  }
}
</script>

<style scoped>
label { display:block }
</style>

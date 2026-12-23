<script setup>
// Экран входа (ЛР11): отправляет POST /api/auth/login, JWT сохраняется.
// Настоящий вход вместо заглушки ЛР3; ошибки показываются текстом.
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/auth.js'

const router = useRouter()

const form = ref({ login: '', password: '' })
const error = ref('')
const isSubmitting = ref(false)

function onSubmit() {
  if (isSubmitting.value) return
  error.value = ''
  isSubmitting.value = true
  login(form.value.login, form.value.password)
    .then(() => {
      form.value = { login: '', password: '' }
      router.push('/')
    })
    .catch((err) => {
      error.value = err.message
    })
    .finally(() => {
      isSubmitting.value = false
    })
}
</script>

<template>
  <main class="page">
    <h1>Вход</h1>
    <form class="form" @submit.prevent="onSubmit" novalidate>
      <label for="login">Логин</label>
      <input id="login" name="login" v-model="form.login" autocomplete="username" />

      <label for="password">Пароль</label>
      <input id="password" name="password" type="password" v-model="form.password" autocomplete="current-password" />

      <p v-if="error" class="error">{{ error }}</p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Входим…' : 'Войти' }}
      </button>
    </form>
    <p class="hint">Учебные учётки: teacher1 / Passw0rd! (создаёт и назначает), admin1 / Passw0rd! (меняет статус своих). Пароли в БД хранятся хэшем.</p>
  </main>
</template>

<style scoped>
.page {
  max-width: 720px;
  margin: 0 auto;
  padding: 16px 20px 40px;
}
.form {
  display: flex;
  flex-direction: column;
  gap: 6px;
}
.form label {
  margin-top: 10px;
  font-weight: 600;
}
.form input {
  padding: 8px 10px;
  border: 1px solid #b8bec8;
  border-radius: 6px;
  font: inherit;
}
.form button {
  margin-top: 16px;
  padding: 10px 18px;
  cursor: pointer;
}
.form button:disabled {
  opacity: 0.6;
  cursor: wait;
}
.error {
  margin: 0;
  color: #b42318;
  font-size: 0.9em;
}
.hint {
  color: #5c6470;
  font-size: 0.9em;
}
</style>

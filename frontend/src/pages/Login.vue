<script setup>
// Страница входа: заготовка без настоящей авторизации.
import { ref } from 'vue'

const login = ref({
  login: '',
  password: ''
})

function submitLogin() {
  window.alert('Авторизация появится вместе с сервером (ЛР5+).')
}
</script>

<template>
  <main class="page">
    <h1>Вход</h1>
    <form class="form" @submit.prevent="submitLogin">
      <label for="login">Логин</label>
      <input id="login" name="login" v-model="login.login" autocomplete="username" />

      <label for="password">Пароль</label>
      <input id="password" name="password" type="password" v-model="login.password" autocomplete="current-password" />

      <button type="submit">Войти</button>
    </form>
    <p class="hint">Заготовка экрана. Настоящая проверка пароля появится вместе с сервером.</p>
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
.hint {
  color: #5c6470;
  font-size: 0.9em;
}
</style>

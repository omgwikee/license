<script setup>
import { ref } from 'vue'

// Какой экран показывать: 'list' | 'new' | 'login'
const screen = ref('list')

// Тестовые заявки (пока без сервера). Имена полей — как в договоре API ЛР2.
const items = ref([
  {
    id: 1,
    number: 'ЗЛ-101',
    title: 'Лицензия MATLAB для кафедры',
    productId: 2,
    status: 'New'
  },
  {
    id: 2,
    number: 'ЗЛ-102',
    title: 'Продление лицензии Microsoft Office',
    productId: 1,
    status: 'InProgress'
  }
])

// Данные формы создания (пока никуда не отправляются — сервер появится в ЛР5+)
const form = ref({
  title: '',
  productId: '',
  description: ''
})

// Данные формы входа (настоящей авторизации ещё нет)
const login = ref({
  login: '',
  password: ''
})

// Заглушка: показать, что кнопка работает
function submitRequest() {
  window.alert('Форма заполнена. Сохранение в базу появится позже, в ЛР5.')
}
</script>

<template>
  <header class="header">
    <strong>Учёт заявок на лицензии ПО</strong>
    <nav class="nav">
      <button type="button" @click="screen = 'list'">Список</button>
      <button type="button" @click="screen = 'new'">Создать</button>
      <button type="button" @click="screen = 'login'">Вход</button>
    </nav>
  </header>

  <!-- Экран 1: список заявок -->
  <main v-if="screen === 'list'" class="page">
    <h1>Список заявок</h1>
    <table>
      <thead>
        <tr>
          <th>Номер</th>
          <th>Программный продукт</th>
          <th>Тема</th>
          <th>Статус</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.number }}</td>
          <td>{{ item.productId }}</td>
          <td>{{ item.title }}</td>
          <td><span class="badge" :class="'status-' + item.status">{{ item.status }}</span></td>
        </tr>
      </tbody>
    </table>
    <p class="hint">Тестовые данные. Сервер и база подключаются позже; статусы: New, InProgress, Closed, Cancelled.</p>
  </main>

  <!-- Экран 2: создание заявки -->
  <main v-else-if="screen === 'new'" class="page">
    <h1>Создание заявки</h1>
    <form class="form" @submit.prevent="submitRequest">
      <label for="title">Тема, 5–80 символов</label>
      <input id="title" name="title" v-model="form.title" autofocus />

      <label for="productId">Программный продукт (productId из справочника)</label>
      <input id="productId" name="productId" type="number" min="1" v-model="form.productId" />

      <label for="description">Описание, 10–500 символов</label>
      <textarea id="description" name="description" rows="4" v-model="form.description"></textarea>

      <button type="submit">Создать</button>
    </form>
    <p class="hint">Кнопка пока ничего не сохраняет: отправка на сервер появится после подключения API.</p>
  </main>

  <!-- Экран 3: вход -->
  <main v-else class="page">
    <h1>Вход</h1>
    <form class="form" @submit.prevent="submitRequest">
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
.header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 8px;
  padding: 12px 20px;
  border-bottom: 1px solid #d0d4dc;
}
.nav {
  display: flex;
  gap: 8px;
}
.page {
  max-width: 720px;
  margin: 0 auto;
  padding: 16px 20px 40px;
}
table {
  width: 100%;
  border-collapse: collapse;
}
th,
td {
  border: 1px solid #d0d4dc;
  padding: 8px 10px;
  text-align: left;
}
th {
  background: #f2f4f8;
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
.form input,
.form textarea {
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
.badge {
  padding: 2px 8px;
  border-radius: 10px;
  font-size: 0.9em;
}
.status-New {
  background: #e3f0e3;
}
.status-InProgress {
  background: #fff2d9;
}
.status-Closed {
  background: #dfe7f3;
}
.status-Cancelled {
  background: #f3dfdf;
}
.hint {
  color: #5c6470;
  font-size: 0.9em;
}
</style>

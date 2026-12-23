<script setup>
// Страница создания заявки. Форма пока не отправляет данные на сервер —
// POST появится в ЛР5+; здесь только маршрут /new и разметка из ЛР3.
import { ref } from 'vue'
import { items } from '../ticketsStore.js'

const form = ref({
  title: '',
  productId: '',
  description: ''
})

// Локальная заглушка: добавляет запись в общий массив, чтобы форму можно было показать.
function submitRequest() {
  const newId = Math.max(0, ...items.value.map((i) => i.id)) + 1
  items.value.push({
    id: newId,
    number: 'ЗЛ-' + (100 + newId),
    title: form.value.title,
    productId: form.value.productId,
    status: 'New'
  })
  form.value = { title: '', productId: '', description: '' }
}
</script>

<template>
  <main class="page">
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
    <p class="hint">Запись добавляется в общий массив ticketsStore.js (без сервера, после F5 пропадёт — это ожидаемо).</p>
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
.hint {
  color: #5c6470;
  font-size: 0.9em;
}
</style>

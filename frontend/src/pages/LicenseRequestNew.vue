<script setup>
// Страница создания заявки: v-model на все поля, productId — число (.number),
// @submit.prevent — Enter и кнопка не перезагружают страницу.
// Валидация клиентская (правила курса): сервер повторит её в ЛР8.
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { addItem } from '../ticketsStore.js'

const router = useRouter()

const form = ref({
  title: '',
  productId: 0,
  description: ''
})

// Ошибки хранятся по полям — показываются рядом с каждым полем.
const errors = ref({
  title: '',
  productId: '',
  description: ''
})

function onCreate() {
  // .value — только в script; в template Vue разворачивает ref сам.
  const title = form.value.title.trim()
  const description = form.value.description.trim()
  const productId = form.value.productId

  errors.value = { title: '', productId: '', description: '' }

  // title: 5–80 символов после trim (один пробел тоже отклоняется).
  if (title.length < 5 || title.length > 80) {
    errors.value.title = 'Тема: от 5 до 80 символов'
    return
  }
  // productId: целое число больше нуля (не строка "2" — спасибо v-model.number).
  if (!Number.isInteger(productId) || productId <= 0) {
    errors.value.productId = 'Выберите существующий продукт (целое число больше 0)'
    return
  }
  // description: 10–500 символов после trim.
  if (description.length < 10 || description.length > 500) {
    errors.value.description = 'Описание: от 10 до 500 символов'
    return
  }

  // Валидно — добавляем в общий массив (единственный, из ticketsStore.js).
  addItem({ title, productId, description })

  // Успех: очистить ошибки и форму, перейти на список.
  errors.value = { title: '', productId: '', description: '' }
  form.value = { title: '', productId: 0, description: '' }
  router.push('/')
}
</script>

<template>
  <main class="page">
    <h1>Создание заявки</h1>
    <form class="form" @submit.prevent="onCreate" novalidate>
      <label for="title">Тема, 5–80 символов</label>
      <input id="title" name="title" v-model="form.title" autofocus />
      <p v-if="errors.title" class="error">{{ errors.title }}</p>

      <label for="productId">Программный продукт (productId из справочника)</label>
      <input id="productId" name="productId" type="number" min="1" v-model.number="form.productId" />
      <p v-if="errors.productId" class="error">{{ errors.productId }}</p>

      <label for="description">Описание, 10–500 символов</label>
      <textarea id="description" name="description" rows="4" v-model="form.description"></textarea>
      <p v-if="errors.description" class="error">{{ errors.description }}</p>

      <button type="submit">Создать</button>
    </form>
    <p class="hint">Запись добавляется в общий массив ticketsStore.js. После F5 пропадёт — ожидаемо: сервера и БД пока нет.</p>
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

<script setup>
// Форма создания (ЛР13): выбор продукта из справочника GET /api/products (D-01),
// валидация, createTicket; после успеха — переход на список.
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket, getProducts } from '../api/tickets.js'
import { applyCreated } from '../ticketsStore.js'

const router = useRouter()

const form = ref({ title: '', productId: 0, description: '' })
const errors = ref({ title: '', productId: '', description: '' })
const apiError = ref('')
const isSubmitting = ref(false)
const products = ref([])

onMounted(async () => {
  try {
    products.value = await getProducts()
  } catch {
    // Список продуктов недоступен — останется ручной ввод числа (ограничение).
  }
})

function onCreate() {
  if (isSubmitting.value) return

  const title = form.value.title.trim()
  const description = form.value.description.trim()
  const productId = form.value.productId

  errors.value = { title: '', productId: '', description: '' }
  apiError.value = ''

  if (title.length < 5 || title.length > 80) {
    errors.value.title = 'Тема: от 5 до 80 символов'
    return
  }
  if (!Number.isInteger(productId) || productId <= 0) {
    errors.value.productId = 'Выберите программный продукт из списка'
    return
  }
  if (description.length < 10 || description.length > 500) {
    errors.value.description = 'Описание: от 10 до 500 символов'
    return
  }

  isSubmitting.value = true
  createTicket({ title, productId, description })
    .then((created) => {
      applyCreated(created)
      form.value = { title: '', productId: 0, description: '' }
      router.push('/')
    })
    .catch((err) => {
      if (err.kind === 'network') {
        apiError.value = 'Нет связи с сервером. Проверьте, что приложение запущено.'
      } else if (err.status === 401) {
        apiError.value = 'Требуется вход: войдите на экране «Вход».'
      } else if (err.status === 403) {
        apiError.value = 'Недостаточно прав: заявки создаёт преподаватель.'
      } else if (err.status === 400) {
        apiError.value = 'Проверьте поля формы.'
      } else {
        apiError.value = 'Сервер не смог обработать запрос.'
      }
    })
    .finally(() => {
      isSubmitting.value = false
    })
}
</script>

<template>
  <main class="page">
    <h1>Создание заявки</h1>
    <form class="form" @submit.prevent="onCreate" novalidate>
      <label for="title">Тема, 5–80 символов</label>
      <input id="title" name="title" v-model="form.title" autofocus />
      <p v-if="errors.title" class="error">{{ errors.title }}</p>

      <label for="productId">Программный продукт</label>
      <select id="productId" name="productId" v-model.number="form.productId">
        <option value="0" disabled>— выберите продукт —</option>
        <option v-for="p in products" :key="p.id" :value="p.id">{{ p.name }}</option>
      </select>
      <p v-if="errors.productId" class="error">{{ errors.productId }}</p>

      <label for="description">Описание, 10–500 символов</label>
      <textarea id="description" name="description" rows="4" v-model="form.description"></textarea>
      <p v-if="errors.description" class="error">{{ errors.description }}</p>

      <p v-if="apiError" class="error">{{ apiError }}</p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаём…' : 'Создать' }}
      </button>
    </form>
    <p class="hint">Создание через API (POST /api/license-requests → 201). Создавать может преподаватель.</p>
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
.form textarea,
.form select {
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

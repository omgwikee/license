<script setup>
// Страница списка: асинхронная загрузка через API-модуль, четыре состояния
// loading / empty / data / error — взаимоисключающие (v-if / v-else-if / v-else).
import { ref, onMounted } from 'vue'
import { getTickets } from '../api/tickets.js'
import { items, applyCreated } from '../ticketsStore.js'
import TicketTable from '../components/TicketTable.vue'

const screen = ref('loading') // 'loading' | 'empty' | 'data' | 'error'
const errorText = ref('')

async function load() {
  screen.value = 'loading'
  try {
    const data = await getTickets()
    items.value = data
    screen.value = data.length > 0 ? 'data' : 'empty'
  } catch (err) {
    errorText.value = err.kind === 'network'
      ? 'Нет связи с сервером. Проверьте, что приложение запущено.'
      : 'Сервер не смог обработать запрос.'
    screen.value = 'error'
  }
}

onMounted(load)
</script>

<template>
  <main class="page">
    <h1>Список заявок</h1>

    <p v-if="screen === 'loading'" class="state">Загрузка…</p>

    <template v-else-if="screen === 'data'">
      <TicketTable :items="items" />
    </template>

    <p v-else-if="screen === 'empty'" class="state">Записей пока нет</p>

    <template v-else>
      <p class="error">{{ errorText }}</p>
      <button type="button" @click="load">Повторить</button>
    </template>

    <p class="hint">Данные приходят из API-модуля (mock или fetch). Статусы: New, InProgress, Closed, Cancelled.</p>
  </main>
</template>

<style scoped>
.page {
  max-width: 720px;
  margin: 0 auto;
  padding: 16px 20px 40px;
}
.state {
  color: #5c6470;
}
.error {
  color: #b42318;
}
.hint {
  color: #5c6470;
  font-size: 0.9em;
}
</style>

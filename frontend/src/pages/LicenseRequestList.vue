<script setup>
// Страница списка: берёт общий массив из store и передаёт таблице через props.
import { items } from '../ticketsStore.js'
import TicketTable from '../components/TicketTable.vue'
</script>

<template>
  <main class="page">
    <h1>Список заявок</h1>
    <TicketTable :items="items" />
    <p class="hint">Тестовые данные из ticketsStore.js. Сервер подключается позже; статусы: New, InProgress, Closed, Cancelled.</p>
  </main>
</template>

<style scoped>
.page {
  max-width: 720px;
  margin: 0 auto;
  padding: 16px 20px 40px;
}
.hint {
  color: #5c6470;
  font-size: 0.9em;
}
</style>

import { ref } from 'vue'

// Общий список заявок. Источник данных — API-модуль (src/api/tickets.js),
// страницы не создают собственных копий массива.
// С ЛР6 id/number/status приходят из ответа API (мока) — на клиенте не вычисляются.
export const items = ref([])

// Добавить созданную запись (целиком из ответа сервера/мока) в общий список.
export function applyCreated(record) {
  items.value.push(record)
  return record
}

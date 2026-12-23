import { ref } from 'vue'

// Единственный общий массив заявок (учебный store без Pinia).
// Имена полей — как в договоре API ЛР2: number, title, productId, status.
export const items = ref([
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

// Учебный счётчик id (следующий свободный). В ЛР6 источник id/number — ответ API.
export const nextId = ref(3)

// Единственная точка добавления заявки: form должна быть уже валидной.
export function addItem({ title, productId, description }) {
  const id = nextId.value
  const record = {
    id,
    number: `ЗЛ-${100 + id}`,
    title,
    productId,
    description,
    status: 'New'
  }
  items.value.push(record)
  nextId.value = id + 1
  return record
}

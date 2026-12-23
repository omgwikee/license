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

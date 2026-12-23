// Mock сервера: та же структура ответа ({ ok, status, data }), реализована на JS.
// Задержка ~500 мс, чтобы UI успел показать «Загрузка…» и заблокированную кнопку.

const delay = (ms) => new Promise((resolve) => setTimeout(resolve, ms))

// Внутренний массив мока — имитация таблицы БД.
const rows = [
  { id: 1, number: 'ЗЛ-101', title: 'Лицензия MATLAB для кафедры', productId: 2, status: 'New', description: 'Нужна лицензия для лабораторных работ по моделированию' },
  { id: 2, number: 'ЗЛ-102', title: 'Продление лицензии Microsoft Office', productId: 1, status: 'InProgress', description: 'Истекает лицензия на рабочей станции' },
  // ЛР11 (XSS-демо): описание со скриптом. В таблице выводится через {{ }} — виден текст, alert НЕ выполняется.
  { id: 3, number: 'ЗЛ-103', title: 'Проверка безопасного вывода', productId: 1, status: 'Closed', description: '<script>alert(1)</script>' }
]

let nextMockId = 3

// Учебный флаг: true → mock отвечает «как 500» (для демонстрации отказа сервера).
export const mockFlags = { force500: false }

export async function mockGetTickets() {
  await delay(500)
  if (mockFlags.force500) {
    return { ok: false, status: 500, data: { message: 'Учебная ошибка сервера' } }
  }
  return { ok: true, status: 200, data: [...rows] }
}

export async function mockCreate(body) {
  await delay(500)
  if (mockFlags.force500) {
    return { ok: false, status: 500, data: { message: 'Учебная ошибка сервера' } }
  }
  if (!body.title || body.title.trim().length < 5 || body.title.trim().length > 80) {
    return { ok: false, status: 400, data: { title: 'Тема: от 5 до 80 символов' } }
  }
  if (!Number.isInteger(body.productId) || body.productId <= 0) {
    return { ok: false, status: 400, data: { productId: 'Неверный продукт' } }
  }
  if (!body.description || body.description.trim().length < 10 || body.description.trim().length > 500) {
    return { ok: false, status: 400, data: { description: 'Описание: от 10 до 500 символов' } }
  }
  // id, number, status формирует «сервер» — экран их не вычисляет сам.
  const record = {
    id: nextMockId,
    number: `ЗЛ-${100 + nextMockId}`,
    title: body.title,
    productId: body.productId,
    description: body.description,
    status: 'New'
  }
  rows.push(record)
  nextMockId += 1
  return { ok: true, status: 201, data: record }
}

// API-клиент. Страницы знают только getTickets и createTicket — URL и mock им не видны.
// USE_MOCK = true → работает без backend; в ЛР12 переключаем на настоящий fetch без изменения экранов.
import { mockGetTickets, mockCreate } from './mockTickets.js'

const USE_MOCK = true

const baseUrl = import.meta.env.VITE_API_BASE_URL

// Ошибка несёт род: 'http' (сервер ответил кодом 4xx/5xx) или 'network' (ответа не было).
function httpError(status) {
  const err = new Error('HTTP ' + status)
  err.kind = 'http'
  err.status = status
  return err
}

export async function getTickets() {
  if (USE_MOCK) {
    const res = await mockGetTickets()
    if (!res.ok) throw httpError(res.status)
    return res.data
  }

  let response
  try {
    response = await fetch(`${baseUrl}/api/license-requests`)
  } catch {
    // Сетевой отказ (URL неверный, сервер не запущен, нет сети) — не подменяем кодом 500.
    const err = new Error('Нет связи с сервером')
    err.kind = 'network'
    throw err
  }
  if (!response.ok) throw httpError(response.status)
  return await response.json()
}

export async function createTicket(body) {
  if (USE_MOCK) {
    const res = await mockCreate(body)
    if (!res.ok) throw httpError(res.status)
    return res.data
  }

  let response
  try {
    response = await fetch(`${baseUrl}/api/license-requests`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    })
  } catch {
    const err = new Error('Нет связи с сервером')
    err.kind = 'network'
    throw err
  }
  if (!response.ok) throw httpError(response.status)
  return await response.json()
}

// API-клиент (ЛР6 + ЛР11): страницы знают только getTickets/createTicket.
// USE_MOCK = true → работает без backend; в real-fetch ветке токен ЛР11 идёт в Authorization.
import { getToken } from './auth.js'
import { mockGetTickets, mockCreate } from './mockTickets.js'

const USE_MOCK = true

const baseUrl = import.meta.env.VITE_API_BASE_URL

// Ошибка несёт род: 'http' (сервер ответил 4xx/5xx) или 'network' (ответа не было).
function httpError(status) {
  const err = new Error('HTTP ' + status)
  err.kind = 'http'
  err.status = status
  return err
}

// Заголовки с JWT (если пользователь вошёл на /login).
function authHeaders(extra = {}) {
  const token = getToken()
  return token
    ? { ...extra, Authorization: 'Bearer ' + token }
    : { ...extra }
}

export async function getTickets() {
  if (USE_MOCK) {
    const res = await mockGetTickets()
    if (!res.ok) throw httpError(res.status)
    return res.data
  }

  let response
  try {
    response = await fetch(`${baseUrl}/api/license-requests`, { headers: authHeaders() })
  } catch {
    // Сетевой отказ — не подменяем кодом 500.
    const err = new Error('Нет связи с сервером. Проверьте, что приложение запущено.')
    err.kind = 'network'
    throw err
  }
  if (response.status === 401) {
    const err = new Error('Требуется вход: войдите на экране «Вход»')
    err.kind = 'http'
    err.status = 401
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
      headers: authHeaders({ 'Content-Type': 'application/json' }),
      body: JSON.stringify(body)
    })
  } catch {
    const err = new Error('Нет связи с сервером. Проверьте, что приложение запущено.')
    err.kind = 'network'
    throw err
  }
  if (response.status === 401) {
    const err = new Error('Требуется вход: войдите на экране «Вход»')
    err.kind = 'http'
    err.status = 401
    throw err
  }
  if (response.status === 403) {
    const err = new Error('Недостаточно прав: заявки создаёт преподаватель')
    err.kind = 'http'
    err.status = 403
    throw err
  }
  if (!response.ok) throw httpError(response.status)
  return await response.json()
}

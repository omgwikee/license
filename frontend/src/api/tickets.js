// API-клиент (ЛР12+ЛР13): по умолчанию (ревью 12.1) — настоящий API на http://localhost:5000;
// mock включается только явным VITE_USE_MOCK=true (в .env или .env.local).
// Страницы видят только функции модуля: getTickets, createTicket, assignTicket, changeStatus, getProducts.
import { getToken } from './auth.js'
import { mockGetTickets, mockCreate } from './mockTickets.js'

const USE_MOCK = (import.meta.env.VITE_USE_MOCK ?? 'false') === 'true'

const baseUrl = import.meta.env.VITE_API_BASE_URL

// Ошибка несёт род: 'http' (сервер ответил 4xx/5xx) или 'network' (ответа не было).
function httpError(status) {
  const err = new Error('HTTP ' + status)
  err.kind = 'http'
  err.status = status
  return err
}

function authHeaders(extra = {}) {
  const token = getToken()
  return token ? { ...extra, Authorization: 'Bearer ' + token } : { ...extra }
}

function networkError() {
  const err = new Error('Нет связи с сервером. Проверьте, что API запущен на ' + baseUrl)
  err.kind = 'network'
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
    response = await fetch(`${baseUrl}/api/license-requests`, { headers: authHeaders() })
  } catch {
    throw networkError()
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
    throw networkError()
  }
  if (!response.ok) throw httpError(response.status)
  return await response.json()
}

// GET /api/products — справочник для выпадающего списка (ЛР13, D-01).
export async function getProducts() {
  if (USE_MOCK) {
    return [
      { id: 1, name: 'Microsoft Office' },
      { id: 2, name: 'MATLAB' }
    ]
  }

  let response
  try {
    response = await fetch(`${baseUrl}/api/products`, { headers: authHeaders() })
  } catch {
    throw networkError()
  }
  if (!response.ok) throw httpError(response.status)
  return await response.json()
}

// PATCH .../assignee — действие Teacher (ЛР11).
export async function assignTicket(id, assigneeUserId) {
  if (USE_MOCK) {
    return { id, assigneeUserId }
  }

  let response
  try {
    response = await fetch(`${baseUrl}/api/license-requests/${id}/assignee`, {
      method: 'PATCH',
      headers: authHeaders({ 'Content-Type': 'application/json' }),
      body: JSON.stringify({ assigneeUserId })
    })
  } catch {
    throw networkError()
  }
  if (!response.ok) throw httpError(response.status)
  return await response.json()
}

// PATCH .../status — действие SoftwareAdmin над своей заявкой (403 на чужую — с ЛР11).
export async function changeStatus(id, status) {
  if (USE_MOCK) {
    return { id, status }
  }

  let response
  try {
    response = await fetch(`${baseUrl}/api/license-requests/${id}/status`, {
      method: 'PATCH',
      headers: authHeaders({ 'Content-Type': 'application/json' }),
      body: JSON.stringify({ status })
    })
  } catch {
    throw networkError()
  }
  if (!response.ok) throw httpError(response.status)
  return await response.json()
}

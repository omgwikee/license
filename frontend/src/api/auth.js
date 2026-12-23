// Фронтовый клиент входа (ЛР11): POST /api/auth/login, JWT хранится в localStorage.
const baseUrl = import.meta.env.VITE_API_BASE_URL

const TOKEN_KEY = 'jwt_token'

export function getToken() {
  return localStorage.getItem(TOKEN_KEY) || ''
}

export function setToken(token) {
  localStorage.setItem(TOKEN_KEY, token)
}

export function logout() {
  localStorage.removeItem(TOKEN_KEY)
}

// Возвращает true при успехе; бросает ошибку с понятным текстом при 401.
export async function login(loginName, password) {
  let response
  try {
    response = await fetch(`${baseUrl}/api/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ login: loginName, password })
    })
  } catch {
    throw new Error('Нет связи с сервером. Проверьте, что приложение запущено.')
  }
  if (response.status === 401) {
    throw new Error('Неверный логин или пароль')
  }
  if (!response.ok) {
    throw new Error('Сервер не смог обработать запрос.')
  }
  const data = await response.json()
  setToken(data.token)
  return data
}

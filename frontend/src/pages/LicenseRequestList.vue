<script setup>
// Страница списка (ЛР13): показывает productName и assigneeUserName из ответа API
// (исправлены дефекты D-01/D-02 ЛР12 — вместо голых id).
import { ref, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { getTickets, assignTicket, changeStatus } from '../api/tickets.js'

// Русские подписи статусов (замечание ревью 3.2): коды в API остаются английскими.
const statusLabels = {
  New: 'Новая',
  InProgress: 'В работе',
  Closed: 'Закрыта',
  Cancelled: 'Отменена',
}
import { getToken } from '../api/auth.js'
import { items } from '../ticketsStore.js'

const router = useRouter()

const screen = ref('loading') // 'loading' | 'empty' | 'data' | 'error'
const errorText = ref('')
const actionError = ref('')
const busyId = ref(null)

// Кто вошёл: из JWT (payload.id, role). Проверки прав дублирует сервер (401/403).
const me = computed(() => {
  try {
    const payload = JSON.parse(atob(getToken().split('.')[1]))
    return { id: Number(payload['nameid']), role: payload.role }
  } catch {
    return null
  }
})

const isTeacher = computed(() => me.value?.role === 'Teacher')
const isAdmin = computed(() => me.value?.role === 'SoftwareAdmin')

// Назначение admin1 (id=2 из seed). Список пользователей — ограничение, см. known-defects.
const adminId = 2

async function assign(item) {
  if (busyId.value) return
  busyId.value = item.id
  actionError.value = ''
  try {
    const updated = await assignTicket(item.id, adminId)
    item.assigneeUserId = updated.assigneeUserId
    item.assigneeUserName = updated.assigneeUserName
  } catch (err) {
    actionError.value = err.message || 'Не удалось назначить исполнителя'
  } finally {
    busyId.value = null
  }
}

// В работу: SoftwareAdmin — только свою заявку; чужую сервер отклонит 403.
async function startWork(item) {
  if (busyId.value) return
  busyId.value = item.id
  actionError.value = ''
  try {
    const updated = await changeStatus(item.id, 'InProgress')
    item.status = updated.status
  } catch (err) {
    actionError.value = err.message || 'Не удалось сменить статус'
  } finally {
    busyId.value = null
  }
}

async function load() {
  screen.value = 'loading'
  try {
    const data = await getTickets()
    items.value = data
    screen.value = data.length > 0 ? 'data' : 'empty'
  } catch (err) {
    if (err.status === 401) {
      router.push('/login')
      return
    }
    errorText.value = err.kind === 'network'
      ? 'Нет связи с API. Проверьте, что сервер запущен на http://localhost:5000'
      : 'Сервер не смог обработать запрос.'
    screen.value = 'error'
  }
}

onMounted(load)
</script>

<template>
  <main class="page">
    <h1>Список заявок</h1>
    <p v-if="me" class="who">Вы вошли как: <strong>{{ me.role }}</strong> (id={{ me.id }})</p>

    <p v-if="screen === 'loading'" class="state">Загрузка…</p>

    <template v-else-if="screen === 'data'">
      <table>
        <thead>
          <tr>
            <th>Номер</th>
            <th>Продукт</th>
            <th>Тема</th>
            <th>Описание</th>
            <th>Исполнитель</th>
            <th>Статус</th>
            <th>Действия</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in items" :key="item.id">
            <td>{{ item.number }}</td>
            <td>{{ item.productName }}</td>
            <td>{{ item.title }}</td>
            <td>{{ item.description }}</td>
            <td>{{ item.assigneeUserName ?? '—' }}</td>
            <td><span class="badge" :class="'status-' + item.status">{{ statusLabels[item.status] || item.status }}</span></td>
            <td class="actions">
              <button
                v-if="isTeacher && !item.assigneeUserId"
                type="button"
                :disabled="busyId === item.id"
                @click="assign(item)"
              >{{ busyId === item.id ? '…' : 'Назначить admin1' }}</button>
              <button
                v-if="isAdmin && item.assigneeUserId === me?.id && item.status === 'New'"
                type="button"
                :disabled="busyId === item.id"
                @click="startWork(item)"
              >{{ busyId === item.id ? '…' : 'В работу' }}</button>
            </td>
          </tr>
        </tbody>
      </table>
      <p v-if="actionError" class="error">{{ actionError }}</p>
    </template>

    <p v-else-if="screen === 'empty'" class="state">Записей пока нет</p>

    <template v-else>
      <p class="error">{{ errorText }}</p>
      <button type="button" @click="load">Повторить</button>
    </template>

    <p class="hint">Данные из API на http://localhost:5000, mock выключен. Продукт и исполнитель — именами из БД.</p>
  </main>
</template>

<style scoped>
.page {
  max-width: 900px;
  margin: 0 auto;
  padding: 16px 20px 40px;
}
.who,
.state,
.hint {
  color: #5c6470;
}
.hint {
  font-size: 0.9em;
}
table {
  width: 100%;
  border-collapse: collapse;
  font-size: 0.95em;
}
th,
td {
  border: 1px solid #d0d4dc;
  padding: 6px 8px;
  text-align: left;
}
th {
  background: #f2f4f8;
}
.actions button {
  padding: 4px 10px;
  cursor: pointer;
}
.badge {
  padding: 2px 8px;
  border-radius: 10px;
  font-size: 0.9em;
}
.status-New {
  background: #e3f0e3;
}
.status-InProgress {
  background: #fff2d9;
}
.status-Closed {
  background: #dfe7f3;
}
.status-Cancelled {
  background: #f3dfdf;
}
.error {
  color: #b42318;
}
</style>

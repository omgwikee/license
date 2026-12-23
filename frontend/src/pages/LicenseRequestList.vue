<script setup>
// Страница списка (ЛР12): сквозной сценарий — вход → создание → назначение → статус.
// Таблица показывает данные из API (USE_MOCK=false); кнопка «В работу» у исполнителя.
import { ref, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { getTickets, assignTicket, changeStatus } from '../api/tickets.js'
import { getToken } from '../api/auth.js'
import { items } from '../ticketsStore.js'
import TicketTable from '../components/TicketTable.vue'

const router = useRouter()

const screen = ref('loading') // 'loading' | 'empty' | 'data' | 'error'
const errorText = ref('')
const actionError = ref('')
const busyId = ref(null)

// Кто вошёл: из JWT (payload.id). Роль приходит в токене; действия проверяет сервер (403).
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

// Назначение: Teacher выбирает исполнителя (администратора ПО) — PATCH /assignee.
const adminId = 2 // учебный id администратора ПО из seed (admin1)

async function assign(item) {
  if (busyId.value) return
  busyId.value = item.id
  actionError.value = ''
  try {
    await assignTicket(item.id, adminId)
    item.assigneeUserId = adminId
  } catch (err) {
    actionError.value = err.message || 'Не удалось назначить исполнителя'
  } finally {
    busyId.value = null
  }
}

// В работу: SoftwareAdmin — только свою заявку; сервер проверит (403 на чужую).
async function startWork(item) {
  if (busyId.value) return
  busyId.value = item.id
  actionError.value = ''
  try {
    await changeStatus(item.id, 'InProgress')
    item.status = 'InProgress'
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
            <td>{{ item.productId }}</td>
            <td>{{ item.title }}</td>
            <td>{{ item.description }}</td>
            <td>{{ item.assigneeUserId ?? '—' }}</td>
            <td><span class="badge" :class="'status-' + item.status">{{ item.status }}</span></td>
            <td class="actions">
              <!-- Назначить: только Teacher и только если исполнитель ещё не назначен -->
              <button
                v-if="isTeacher && !item.assigneeUserId"
                type="button"
                :disabled="busyId === item.id"
                @click="assign(item)"
              >{{ busyId === item.id ? '…' : 'Назначить admin1' }}</button>
              <!-- В работу: только SoftwareAdmin и только своя (сервер откажет 403 на чужую) -->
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

    <p class="hint">Данные из API ({{ 'http://localhost:5000' }}), mock выключен. Один id — в UI, Network и SQL.</p>
  </main>
</template>

<style scoped>
.page {
  max-width: 860px;
  margin: 0 auto;
  padding: 16px 20px 40px;
}
.who {
  color: #5c6470;
}
.state {
  color: #5c6470;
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
.hint {
  color: #5c6470;
  font-size: 0.9em;
}
</style>

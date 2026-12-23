# Отчёт. ЛР4 — компоненты и маршруты Vue

Тема №26 — «Лицензия на программу» · Ефимов Александр · ТРИС-2-23

## Три маршрута

| Адрес | Страница | Что видно |
| --- | --- | --- |
| `http://localhost:5173/` | `src/pages/LicenseRequestList.vue` | таблица тестовых заявок |
| `http://localhost:5173/new` | `src/pages/LicenseRequestNew.vue` | форма создания (title, productId, description) |
| `http://localhost:5173/login` | `src/pages/Login.vue` | логин и пароль |

Адреса проверены ручным вводом в адресной строке (Enter), не только кликами по меню.

## Дерево src/

```
frontend/src/
├── main.js                ← createApp(App).use(router).mount('#app')
├── App.vue                ← AppHeader + router-view
├── router.js              ← createRouter + createWebHistory, три маршрута
├── ticketsStore.js        ← единственный общий массив заявок
├── components/
│   ├── AppHeader.vue      ← меню из router-link, виден на всех маршрутах
│   └── TicketTable.vue    ← таблица, обязательный prop items
└── pages/
    ├── LicenseRequestList.vue
    ├── LicenseRequestNew.vue
    └── Login.vue
```

(Имена страниц адаптированы к теме: главный объект — заявка на лицензию `LicenseRequest`, путь API из ЛР2 — `/api/license-requests`.)

## Схема «AppHeader снаружи, router-view внутри»

```
┌─────────────────────────────────────────────┐
│  App.vue                                    │
│  ┌───────────────────────────────────────┐  │
│  │  AppHeader  (router-link: /  /new  /login) │
│  └───────────────────────────────────────┘  │
│  ┌───────────────────────────────────────┐  │
│  │  <router-view />                      │  │
│  │     сейчас один из экранов:           │  │
│  │     • LicenseRequestList  путь /      │  │
│  │     • LicenseRequestNew   путь /new   │  │
│  │     • Login               путь /login │  │
│  └───────────────────────────────────────┘  │
└─────────────────────────────────────────────┘
```

Шапка не копируется в страницы: один `AppHeader` в `App.vue` выше `<router-view />`, поэтому меню не пропадает при смене маршрута.

## Данные

Таблица получает массив через props — источник один, `ticketsStore.js`:

- `LicenseRequestList.vue`: `<TicketTable :items="items" />`, где `items` импортирован из `ticketsStore.js`;
- `TicketTable.vue`: `defineProps({ items: { type: Array, required: true } })`, собственной копии массива (`ref([...props.items])`) нет;
- `LicenseRequestNew.vue` добавляет новую запись в тот же общий массив — поэтому она сразу видна в списке (без перезагрузки страницы).

Фраза для защиты: **«таблица получает массив через props, источник — ticketsStore.js»**.

## Маршрут Vue ≠ запрос API

`/new` — маршрут внутри Vue: какой экран показать человеку. `POST /api/license-requests` — будущий HTTP-запрос к серверу (порт 5000, из договора API ЛР2). На схеме архитектуры ЛР2 это разные стрелки; форма на `/new` сама запись на сервере не создаёт.

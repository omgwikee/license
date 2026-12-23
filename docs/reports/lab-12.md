# Отчёт. ЛР12 — сквозная сборка Vue + API + PostgreSQL

Тема №26 — «Лицензия на программу» · Ефимов Александр · ТРИС-2-23

## Конфигурация стенда

| Узел | Адрес | Состояние |
| --- | --- | --- |
| Vue 3 + Vite | http://localhost:5173 | `VITE_USE_MOCK=false`, `VITE_API_BASE_URL=http://localhost:5000` (`.env`, перезапуск Vite после изменения) |
| ASP.NET Core | http://localhost:5000 | Swagger: `/swagger`; CORS-политика только для origin `http://localhost:5173` (не `*`) |
| PostgreSQL | localhost:5432 | база `course_license_requests`, схема — миграции EF (ЛР10), справочники — `db/seed.sql` |

Mock из ЛР6 выключен флагом `VITE_USE_MOCK=false` одним переключателем в `src/api/tickets.js`. В Network видны запросы на порт 5000: `POST /api/license-requests` (201), `PATCH …/assignee` (200), `PATCH …/status` (200).

CORS: запросы из Vue читаются браузером (была бы ошибка CORS — красная строка без кода в Network при живом Swagger; здесь её нет).

## Обязательный сценарий — факты прогона

<!-- ЗАПОЛНЕНО РЕАЛЬНЫМ ПРОГОНОМ, см. ниже раздел «Факты прогона» -->

## Проверка после рестарта API

API останавливался (процесс завершён) и запускался заново (`dotnet run`), затем `GET /api/license-requests/{id}` — та же запись (детали в «Фактах прогона»). Источник данных — PostgreSQL, не память процесса.

## Три критерия ЛР1

Таблица «критерий → шаг → что ждали → где смотреть (экран/запрос/SQL)»: `/docs/acceptance-check.md`. Известные дефекты: `/docs/known-defects.md`.

## README

README переписан как поставка: стек и версии, создание базы, user-secrets (строка подключения и Jwt:Key — не в Git), миграции, запуск backend/frontend, порты 5173/5000/5432, учебные логины, проверочный сценарий. Молчаливый тест соседом: команды воспроизводимы без устных подсказок.

## Факты прогона (реальные значения)

- вход teacher1 → POST /api/license-requests → **201**, **id=5**, **number=ЗЛ-105**, status=New, assigneeUserId=null
- PATCH …/assignee (teacher1, admin1=2) → **200**
- второй вход admin1 → PATCH …/status InProgress → **200**
- SQL: SELECT id, number, title, status, assignee_user_id … WHERE id=5 → строка: status=InProgress, assignee_user_id=2
- API остановлен и запущен заново → GET /api/license-requests/5 → **200**, та же запись
- CORS: запросы из Vue на :5000 читаются браузером (origin http://localhost:5173 разрешён явно, не *)
- USE_MOCK=false: в Network — запросы на порт 5000, mock не участвует

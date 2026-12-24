# Система учёта заявок на лицензии программного обеспечения

Лабораторные работы 1–12 · КГЭУ · ТРИС-2-23 · Ефимов Александр

Тема: №26 — «Лицензия на программу». Web-система регистрации и обработки заявок преподавателей на получение лицензий на ПО: создание → назначение администратора ПО → выполнение → закрытие.

Статус темы: **утверждена** (решение преподавателя — в `docs/project-proposal.md` и `docs/lab-01-requirements.md`).

## Стек

Node.js 22 (Vue 3 + Vite) · .NET 8 (ASP.NET Core, EF Core, Npgsql) · PostgreSQL 16

## Архитектура (схема ЛР2)

```
Vue 3 :5173  ──HTTP/JSON──►  ASP.NET Core :5000  ──SQL──►  PostgreSQL :5432
```

Прямой стрелки «браузер → база» нет: правила (валидация, роли, статусы) проверяет сервер.

## Подготовка (чистое рабочее место)

1. Установить .NET SDK 8+, Node.js LTS, PostgreSQL 16. Создать базу:
   ```
   createdb course_license_requests
   ```
2. Строку подключения и секрет JWT задать локально (НЕ коммитится):
   ```
   cd backend
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_license_requests;Username=postgres;Password=ВАШ_ПАРОЛЬ"
   dotnet user-secrets set "Jwt:Key" "длинная-строка-минимум-32-символа"
   ```
3. Применить миграции (создают таблицы `users`, `software_products`, `license_requests`):
   ```
   dotnet ef database update
   ```
4. Заполнить справочники и учебные данные:
   ```
   psql -d course_license_requests -f db/seed.sql
   ```

## Запуск

Терминал 1 — API:
```
cd backend
dotnet run
```
→ Swagger: http://localhost:5000/swagger

Терминал 2 — клиент:
```
cd frontend
npm install
npm run dev
```
→ Открыть адрес Vite, обычно http://localhost:5173

Порты: Vue **5173**, API **5000**, PostgreSQL **5432** (CORS на сервере разрешён только для http://localhost:5173).

## Учебные логины (пароли в БД хранятся хэшем PBKDF2)

| Логин | Роль | Права |
| --- | --- | --- |
| `teacher1` | Преподаватель | создаёт заявки, назначает исполнителя |
| `admin1` | Администратор ПО | меняет статус только своих заявок |
| `admin2` | Администратор ПО | (для проверки отказа 403 на чужой заявке) |
| `manager1` | Руководитель | просматривает |

Пароль всех учёток: `Passw0rd!` (учебный контур). Вход: POST `/api/auth/login`, токен — в `Authorization: Bearer`; в Swagger — кнопка Authorize.

## Проверочный сценарий (три критерия ЛР1)

1. Войти как `teacher1` → «Создать» → заполнить форму → **Создать** → в списке появилась заявка со статусом `New`.
2. В её строке нажать **«Назначить admin1»** → исполнитель записан, статус остался `New`.
3. Выйти, войти как `admin1` → в той же строке **«В работу»** → статус `InProgress`.
4. Один и тот же `id`/`number` сверить в трёх местах: строка таблицы (UI), Response запроса в Network (F12), `SELECT id, number, title, status, assignee_user_id FROM license_requests WHERE id = …;` в psql.
5. Остановить API (Ctrl+C), запустить снова → обновить страницу → запись на месте.

## Ограничения

- Данные постоянные (PostgreSQL), но восстановление после сбоя БД — вне курса.
- Без входа действия запрещены: 401; чужие действия: 403; нарушение правил статусов: 409. DELETE нет — отмена это статус `Cancelled`.
- Известные дефекты: `docs/known-defects.md`. Проверка критериев: `docs/acceptance-check.md`.

## Документы

- `docs/project-proposal.md`, `docs/lab-01-requirements.md` — ЛР1
- `docs/architecture.md`, `docs/data-model.md`, `docs/api-contract.md`, `docs/requirements-matrix.md` — ЛР2
- `docs/reports/` — отчёты ЛР4–ЛР12
- `docs/role-matrix.md` — матрица ролей (ЛР11)
- `docs/api-collection/` — коллекция Postman (ЛР8)
- `db/` — SQL-скрипты (ЛР9; схема-справка, источник схемы — миграции EF)

## Быстрый запуск (Windows)

Один раз: двойной щелчок `setup.bat` (спросит пароль PostgreSQL, поставит секреты, миграции, данные).

Каждый день: двойной щелчок `start.bat` — откроются два окна (API :5000 и клиент :5173) и браузер на http://localhost:5173. Логины: teacher1 / admin1 / manager1, пароль Passw0rd!

Остановка — закрыть оба чёрных окна. Ручной запуск описан выше.

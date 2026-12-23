# Отчёт. ЛР11 — вход и права

Тема №26 — «Лицензия на программу» · Ефимов Александр · ТРИС-2-23

## Выбранный способ входа

**JWT в заголовке `Authorization: Bearer …`** (без cookie — один способ, как требует методичка). Токен выдаёт `POST /api/auth/login` (логин + пароль → 200 с `token` или 401). В Swagger добавлена кнопка Authorize (Bearer). Секрет подписи JWT — в user-secrets (`Jwt:Key`), не в Git.

## Пароли — хэш, не текст

- `Models/User.PasswordHash` — строка хэша; миграция `AddUserPasswordHash` добавила столбец `password_hash` в `users`.
- Хэшер: PBKDF2 (SHA-256, 100 000 итераций, случайная соль на пароль) — проверенный алгоритм с солью, не Base64 и не самописная схема. Формат: `iterations.salt.hash`.
- `db/seed.sql` вставляет учебных пользователей сразу с хэшами; открытых паролей в таблице нет. Учебные логины/пароли (teacher1/admin1/admin2/manager1 — `Passw0rd!`) разрешены в README, т.к. это учебный контур.
- `git grep -i password` находит только имена ключей, не секреты.

## Проверки (реальный запуск)

| Проверка | Ожидание | Факт |
| --- | --- | --- |
| POST без входа | 401 | ✔ `401 Unauthorized` |
| POST под SoftwareAdmin | 403 | ✔ (создавать может только Teacher) |
| PATCH assignee под SoftwareAdmin | 403 | ✔ |
| PATCH status без исполнителя | 409 | ✔ |
| PATCH status чужим исполнителем (admin2, заявка назначена admin1) | 403 | ✔ «Статус меняет только назначенный исполнитель» |
| PATCH status назначенным исполнителем (admin1) | 200, статус InProgress | ✔ |
| Логин с неверным паролем | 401 | ✔ |

Различение: 401 — личность не установлена (нет/битый токен); 403 — личность известна, действие запрещено матрицей; 409 — правило процесса (нет исполнителя). «Чужой id» проверяется в сервисе: `item.AssigneeUserId != userId → forbidden`.

## Экран /login и XSS

- `pages/Login.vue` отправляет `POST /api/auth/login` (Network: 200 + token), при 401 показывает «Неверный логин или пароль». Токен хранится в localStorage; `api/tickets.js` прикладывает `Authorization: Bearer` в real-fetch ветке.
- Пользовательский текст (описание) выводится только через `{{ item.description }}`, не через `v-html`. В описание записано `<script>alert(1)</script>` — на экране виден текст тега, alert не всплывает (интерполяция экранирует HTML).

## Артефакты

- `/docs/role-matrix.md` — матрица «роль × действие» с ролями ЛР1 и путями API ЛР2.
- `Auth/` — JwtSettings, AuthService (проверка пароля, выдача JWT с claim NameIdentifier и Role).
- Права на эндпоинтах: `[Authorize(Roles = Roles.Teacher)]` на POST/assignee; `[Authorize]` на GET и status; `/health`, `/info` — Anonymous (проверки процесса).

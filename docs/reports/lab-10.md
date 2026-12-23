# Отчёт. ЛР10 — EF Core: сервер пишет в базу

Тема №26 — «Лицензия на программу» · Ефимов Александр · ТРИС-2-23

## Соответствие модели C# и PostgreSQL (сверка с ЛР9)

| C# | PostgreSQL (snake_case) |
| --- | --- |
| `LicenseRequest` → таблица `license_requests` | `license_requests` |
| `Id / Number / Title / Description / Status` | `id / number / title / description / status` |
| `ProductId` (FK → `SoftwareProduct`) | `product_id` |
| `CreatedAt` (DateTimeOffset) | `created_at` (timestamptz) |
| `CreatedByUserId` (FK → `User`) | `created_by_user_id` |
| `AssigneeUserId` — int? (nullable) | `assignee_user_id` — NULL |

Имена таблиц/столбцов заданы явно в `AppDbContext.OnModelCreating` — один в один с `schema.sql` из ЛР9. CHECK (статус, роль), UNIQUE (`number`, `login`, `name`) и оба индекса (`license_requests_status_idx`, `license_requests_product_id_idx`) вошли в миграцию.

## Пакеты и миграция

- `Microsoft.EntityFrameworkCore.Design` 8.0.11, `Npgsql.EntityFrameworkCore.PostgreSQL` 8.0.11, инструмент `dotnet-ef` 8.0.11.
- `dotnet ef migrations add InitialCreate` → папка `Migrations/` в Git.
- `dotnet ef database update` → таблицы созданы в PostgreSQL (учебная база `course_license_requests`, пересоздана пустой — миграция теперь источник схемы, `schema.sql` остаётся справкой).

## Строка подключения — вне Git

`dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=...;Username=postgres;Password=..."` — user-secrets хранится вне репозитория. В `appsettings.json` только шаблон без настоящего пароля. `git grep dblocalpw...` — пусто (проверено перед коммитом); проверка `git grep -i password` находит только имя ключа в шаблоне.

## Сервис переведён с памяти на EF

`LicenseRequestService` теперь работает через `AppDbContext` (AddDbContext + AddScoped вместо Singleton): `Create` — `Add` + `SaveChanges` (id/number/Status: "New" задаёт сервер), `GetAll`/`GetById` — LINQ-запросы, оба PATCH — `SaveChanges`. Контроллер не менялся. Учебный сбой `!!` (Development-only) сохранён из ЛР8.

Пара «LINQ / SQL» для защиты:

```csharp
_db.LicenseRequests.FirstOrDefault(r => r.Id == id)
```
```sql
SELECT * FROM license_requests WHERE id = {id} LIMIT 1;
```

## Рестарт-тест (обязательный) — факты

1. API запущен на http://localhost:5000 → POST создал запись: `id` и `number` зафиксированы.
2. API остановлен (Ctrl+C / завершение процесса).
3. `dotnet run` снова.
4. `GET /api/license-requests/{id}` → те же `number`, `title`, `status`.

| Поле | До рестарта | После рестарта |
| --- | --- | --- |
| id | одинаков | одинаков |
| number | одинаков | одинаков |
| title | одинаков | одинаков |
| status | одинаков | одинаков |

Плюс контрольный SQL: `SELECT id, number, title, status FROM license_requests WHERE id = {id};` — строка в PostgreSQL, а не в памяти. Данные переживают перезапуск — List<> больше не источник.

## Ограничения

DELETE по-прежнему отсутствует; миграции не редактируются руками — изменение модели = новая миграция. Клиент Vue не трогался (JSON и коды ЛР8 не менялись).

## Факты прогона (реальные значения)

- POST /api/license-requests → **id=6**, **number=ЗЛ-106**, status=New (created_at, product_id — из тела/сервера)
- API остановлен (процесс убит) и запущен заново: `dotnet run`
- GET /api/license-requests/6 после рестарта → **200**, те же number/title/status
- контрольный SQL `SELECT id, number, title, status FROM license_requests WHERE id = 6;` — строка найдена в PostgreSQL
- справочные данные (users, software_products) заполнены из db/seed.sql — FK произведения пройден

# Отчёт. ЛР8 — REST: создание, чтение, назначение и статус

Тема №26 — «Лицензия на программу» · Ефимов Александр · ТРИС-2-23

## Маршруты (путь и поля согласованы с договором API из ЛР2)

| Метод и путь | Успех | Отказы |
| --- | --- | --- |
| `POST /api/license-requests` | `201` + `Location`, тело: `id`, `number`, `status: "New"`, `assigneeUserId: null` | `400` — валидация DTO |
| `GET /api/license-requests` | `200`, массив (в т.ч. `[]`) | — |
| `GET /api/license-requests/{id}` | `200` | `404` — id нет |
| `PATCH /api/license-requests/{id}/assignee` | `200` | `404` |
| `PATCH /api/license-requests/{id}/status` | `200` | `404`, `409` — правило процесса |

DELETE нет; общий PATCH «изменить всё» не делался — назначение и статус разделены.

## Слои

- `Dtos/CreateLicenseRequestDto.cs` — вход создания: **только** `title`, `productId`, `description` (клиент не задаёт `id`/`number`/`status`/исполнителя — их во входном DTO нет); валидация атрибутами (`[Required]`, `[MinLength]`, `[Range]`…) + `[ApiController]` → автоматический 400.
- `Dtos/LicenseRequestResponseDto.cs` — ответ по контракту ЛР2.
- `Models/LicenseRequest.cs` — сущность хранения (память; PostgreSQL — ЛР10).
- `Services/LicenseRequestService.cs` — правила процесса: счётчик `id`/`number`, `status: "New"` всегда от сервера, список в памяти; `InProgress` без назначенного исполнителя или не исполнителем → **409** (не 400).
- `Controllers/LicenseRequestsController.cs` — тонкий: принял HTTP → сервис → код. Кто «пользователь» сегодня: заголовок `X-User-Id` (авторизация — ЛР11; 403 не вводился, «чужой» переход тоже 409).

## Проверенные сценарии (реальный запуск)

| Сценарий | Ожидание | Факт |
| --- | --- | --- |
| POST нормальная заявка | `201`, тело с `id`, `number` «ЗЛ-…», `status: "New"`, `assigneeUserId: null` | ✔ |
| POST тема `abc` | `400` | ✔ |
| GET список | `200` и массив; пустой — `200` и `[]` (не 404) | ✔ |
| GET `/999999` | `404` (не 500) | ✔ |
| PATCH status без исполнителя | `409` ProblemDetails | ✔ |
| PATCH assignee → PATCH status исполнителем | `200`, статус `InProgress` | ✔ |
| POST `!!Учебный сбой…` | `500` ProblemDetails **без stack trace**; в логе строка `CreateLicenseRequest failed; productId=2; error=InvalidOperationException` | ✔ |

## Учебный сбой и лог

В `LicenseRequestService.Create` оставлен Development-only флаг: тема, начинающаяся с `!!`, после успешной валидации бросает `InvalidOperationException` — для демонстрации. Клиент получает `ProblemDetails` (только код и заголовок, без стека, путей и тела запроса); на сервере — одна понятная строка лога (операция + `productId` + тип ошибки, без полного JSON).

## Коллекция

`/docs/api-collection/license-requests.postman_collection.json` — импортировать в Postman, базовый URL `http://localhost:5000`. В коллекции: создание (201), короткая тема (400), список, несуществующий id (404), статус без исполнителя (409), назначение (200), статус исполнителем (200), учебный сбой (500).

## Ограничения

Данные в памяти: после перезапуска сервера список пуст — это ожидаемо. Настоящее хранение (PostgreSQL) — ЛР10, авторизация — ЛР11.

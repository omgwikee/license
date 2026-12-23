# Отчёт. ЛР7 — каркас ASP.NET Core Web API

Тема №26 — «Лицензия на программу» · Ефимов Александр · ТРИС-2-23

## Что сделано

- Папка `/backend` рядом с `/frontend` (не внутри): проект `backend.csproj` (.NET 8), `Program.cs`, `Properties/launchSettings.json` с профилем `http` на **http://localhost:5000** (как на схеме ЛР2).
- **Swagger** включён в Development (`UseSwagger` + `UseSwaggerUI`): адрес `http://localhost:5000/swagger`.
- **GET /health** — Minimal API, возвращает `200` и `ok`. Это проверка доступности процесса (liveness): она **не принимает** `title`/`productId`/`description` и **не доказывает**, что создание заявок работает.
- **GET /info** — имя приложения, среда (Development), пометка «ЛР7».
- Слои: `Controllers/` (`LicenseRequestsController` — тонкий контроллер с тестовым `GET /api/license-requests/ping`), `Services/` (`ILicenseRequestService` + `LicenseRequestService` — заготовка правил), `Models/`, `Data/` (заготовки-README). В Git лежат все четыре папки.
- **DI**: `builder.Services.AddSingleton<ILicenseRequestService, LicenseRequestService>()` в Program.cs; контроллер получает сервис через конструктор, не через `new`. На ЛР10 реализацию сменят на PostgreSQL без переписывания контроллера.
- Vue/CORS не подключались — стыковка клиента с API в ЛР12.
- `bin/` и `obj/` исключены из Git (`.gitignore`).

## Проверка запуска

`dotnet restore` и `dotnet run` проходят без ошибок; терминал пишет `Now listening on: http://localhost:5000`.

| Адрес | Результат |
| --- | --- |
| `http://localhost:5000/swagger` | интерактивная страница Swagger (Development) |
| `http://localhost:5000/health` | `200`, тело `ok` |
| `http://localhost:5000/info` | `200`, JSON: имя приложения, среда `Development`, `ЛР7` |
| `http://localhost:5000/api/license-requests/ping` | `200`, сообщение от сервиса через DI |

## Чеклист «/health ≠ создание»

| Утверждение | да/нет |
| --- | --- |
| /health возвращает 200 без тела заявки | да |
| /health не принимает title, siteId (productId), description | да |
| Успешный /health не доказывает работу POST | да |
| Создание главного объекта относится к ЛР8 | да |
| README прямо объясняет это различие | да |
| Swagger и /health проверены отдельно | да |

Сервис зарегистрирован через DI, чтобы контроллер не создавал реализацию через `new`. Полный CRUD не пишется: DELETE на курсе не используется, отмена позже будет статусом `Cancelled`.

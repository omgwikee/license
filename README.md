Система учёта заявок на лицензии программного обеспечения
Лабораторная работа №1

Студент: Ефимов Александр
Группа: ТРИС-2-23
Тема: №26 — «Лицензия на программу»

Описание

Web-система предназначена для регистрации и обработки заявок преподавателей на получение лицензий на программное обеспечение.

Основной процесс системы:

создание заявки → назначение администратора ПО → выполнение → закрытие заявки.

Стек:
Vue 3
ASP.NET Core
PostgreSQL

Документы:
docs/project-proposal.md — заявка на тему
docs/lab-01-requirements.md — техническое задание
docs/architecture.md — схема из трёх узлов (ЛР2)
docs/data-model.md — ER-диаграмма и проверка 3НФ (ЛР2)
docs/api-contract.md — таблица API и примеры JSON (ЛР2)
docs/requirements-matrix.md — критерий → поле → запрос (ЛР2)

Запуск клиента (ЛР3)

Нужен Node.js LTS. Из корня репозитория:

    cd frontend
    npm install
    npm run dev

Открыть адрес Vite, обычно http://localhost:5173. В браузере доступны три экрана: список заявок, создание заявки, вход (переключение кнопками в шапке).

Запуск backend (ЛР7)

Нужен .NET SDK 8+. Из корня репозитория:

    cd backend
    dotnet restore
    dotnet run

Факты:

API: http://localhost:5000
Swagger: http://localhost:5000/swagger (режим Development)
Проверка доступности: http://localhost:5000/health
Сведения: http://localhost:5000/info

Данные заявок пока в памяти, после перезапуска пропадут. /health проверяет только доступность процесса (liveness), а не создание заявки — настоящее создание появится в ЛР8.

REST-операции с заявками (ЛР8)

    POST   /api/license-requests            создать (201)
    GET    /api/license-requests            список (200, пустой — 200 и [])
    GET    /api/license-requests/{id}       одна запись (200 / 404)
    PATCH  /api/license-requests/{id}/assignee   назначить исполнителя (200)
    PATCH  /api/license-requests/{id}/status     сменить статус (200 / 409)

Коллекция запросов: docs/api-collection/license-requests.postman_collection.json — импортировать в Postman, базовый URL http://localhost:5000. Кто «пользователь» сегодня: заголовок X-User-Id (авторизация — ЛР11). Учебный сбой для демонстрации безопасного 500: тема, начинающаяся с "!!" (Development-only, описан в docs/reports/lab-08.md). Данные пока в памяти: после перезапуска сервера список пуст.

PostgreSQL и SQL (ЛР9)

Нужен установленный PostgreSQL. Пароль — тот, что задали при установке PostgreSQL, в файлы не кладём.

    createdb course_license_requests
    psql -d course_license_requests -f db/schema.sql
    psql -d course_license_requests -f db/seed.sql
    psql -d course_license_requests -f db/queries.sql

Схема применима повторно (DROP ... IF EXISTS CASCADE в начале schema.sql — только учебное пересоздание, DELETE в приложении по-прежнему отсутствует). Серверный код C# к базе на этой работе не подключается.

EF Core и PostgreSQL (ЛР10)

Пакеты: Microsoft.EntityFrameworkCore.Design, Npgsql.EntityFrameworkCore.PostgreSQL; инструмент dotnet-ef.

Строка подключения — НЕ в Git: задайте её локально через user-secrets (пароль свой, при установке PostgreSQL):

    cd backend
    dotnet user-secrets init
    dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_license_requests;Username=postgres;Password=ВАШ_ПАРОЛЬ"

Миграции:

    dotnet ef migrations add InitialCreate
    dotnet ef database update

Папка Migrations в Git обязательна. Рестарт-тест: создали заявку через API → остановили API → запустили снова → GET по id возвращает ту же запись (данные в PostgreSQL, а не в памяти). Изменили модель — новая миграция, применённые не редактируются. schema.sql из ЛР9 — справка; источник схемы — миграции.

После применения миграции заполните справочные данные (пользователи, продукты, учебные заявки):

    psql -d course_license_requests -f db/seed.sql

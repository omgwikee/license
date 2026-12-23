# Отчёт. ЛР9 — PostgreSQL и SQL

Тема №26 — «Лицензия на программу» · Ефимов Александр · ТРИС-2-23

## Схема (db/schema.sql)

Три таблицы, имена snake_case, согласованы с моделью ЛР2 и JSON ЛР8:

| Таблица | Назначение | Ключи |
| --- | --- | --- |
| `users` | преподаватель / администратор ПО / руководитель | PK `id`; CHECK роли; UNIQUE `login` |
| `software_products` | справочник программных продуктов (аналог «участков») | PK `id`; UNIQUE `name` |
| `license_requests` | главный объект — заявка на лицензию | PK `id`; UNIQUE `number`; FK `product_id` → справочник; FK `created_by_user_id`, `assignee_user_id` → users |

- 3НФ как в ЛР2: название продукта хранится один раз в `software_products`, в заявке только `product_id`.
- `status text NOT NULL CHECK (status IN ('New','InProgress','Closed','Cancelled'))` — других значений база не примет.
- `assignee_user_id integer NULL` — новая заявка ещё не назначена (NULL, не ноль и не пустая строка).
- `created_at timestamptz NOT NULL DEFAULT now()`.
- Индексы с комментариями «зачем»: `license_requests_status_idx` (фильтр списка по статусу), `license_requests_product_id_idx` (выборка заявок продукта).
- Пересоздание: в начале схемы `DROP TABLE IF EXISTS ... CASCADE` — учебная схема применяется повторно.

## Данные (db/seed.sql)

3 пользователя (по одной роли из ЛР1), 2 продукта, 4 заявки — **все четыре статуса** (New, InProgress, Closed, Cancelled); у New исполнитель NULL. Вставка со статусом `Done` закомментирована с пояснением: раскомментировать → PostgreSQL отказывает по CHECK (демонстрация на защите).

## Запросы (db/queries.sql) — факты выполнения

Выполнены на PostgreSQL 16 (учебная база, не служебная `postgres`):

1. Фильтр + сортировка: `WHERE status='New' ORDER BY created_at DESC` → «ЗЛ-101».
2. JOIN: выводит `product_name` («MATLAB», «Microsoft Office») из справочника, не только id.
3. GROUP BY: `New=1, InProgress=1, Closed=1, Cancelled=1` — сводка для роли «руководитель».
4. JOIN + GROUP BY: количество заявок на каждый продукт.

## Запуск (команды из README)

```
createdb course_license_requests
psql -d course_license_requests -f db/schema.sql
psql -d course_license_requests -f db/seed.sql
psql -d course_license_requests -f db/queries.sql
```

Пароль базы в файлы не записывается: «пароль тот, что задали при установке PostgreSQL». Серверный код C# к базе на этой работе не подключается (EF Core — ЛР10); DELETE в приложении по-прежнему отсутствует — DROP в скрипте только для учебного пересоздания схемы.

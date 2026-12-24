-- ЛР9. Схема PostgreSQL: система учёта заявок на лицензии ПО
-- Тема №26 «Лицензия на программу» · Ефимов Александр · ТРИС-2-23
-- Повторный запуск: DROP ... IF EXISTS CASCADE в начале — только для учебного пересоздания схемы.
--
-- Ревью (исправления):
--   9.1 КРИТИЧНО: все строки — varchar(n) (НЕ text), длины совпадают с моделью EF (HasMaxLength).
--   9.3: роли и статусы вынесены в таблицы-справочники, из users/license_requests — FK (вместо CHECK).

DROP TABLE IF EXISTS license_requests CASCADE;
DROP TABLE IF EXISTS software_products CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS request_statuses CASCADE;
DROP TABLE IF EXISTS roles CASCADE;

-- Справочник ролей: код — английский (его видит API), name_ru — русская подпись для UI.
CREATE TABLE roles (
    code    varchar(50)  PRIMARY KEY,
    name_ru varchar(100) NOT NULL
);

-- Справочник статусов заявки.
CREATE TABLE request_statuses (
    code    varchar(20) PRIMARY KEY,
    name_ru varchar(50) NOT NULL
);

-- Пользователи: преподаватель (создаёт/назначает), администратор ПО (исполнитель), руководитель (смотрит).
CREATE TABLE users (
    id            integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    login         varchar(100) NOT NULL UNIQUE,
    full_name     varchar(200) NOT NULL,
    password_hash varchar(500) NULL,                  -- добавлен миграцией ЛР11 (JWT)
    role          varchar(50)  NOT NULL REFERENCES roles (code)
);

-- Справочник программных продуктов (аналог «участков» из примера курса).
CREATE TABLE software_products (
    id   integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name varchar(200) NOT NULL UNIQUE
);

-- Главный объект: заявка на лицензию. Название продукта НЕ дублируется текстом (3НФ) — только FK product_id.
CREATE TABLE license_requests (
    id                  integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    number              varchar(50)  NOT NULL UNIQUE,  -- человеческий номер «ЗЛ-101», не замена id
    title               varchar(80)  NOT NULL,
    description         varchar(500) NOT NULL,
    product_id          integer      NOT NULL REFERENCES software_products (id),
    status              varchar(20)  NOT NULL REFERENCES request_statuses (code),
    created_at          timestamptz  NOT NULL DEFAULT now(),
    created_by_user_id  integer      NOT NULL REFERENCES users (id),
    assignee_user_id    integer      NULL REFERENCES users (id) -- NULL: новая заявка ещё не назначена
);

-- Индекс по статусу: ускоряет фильтр списка по статусу (например, «все New»).
CREATE INDEX license_requests_status_idx ON license_requests (status);
-- Индекс по внешнему ключу справочника: ускоряет выборку заявок конкретного продукта.
CREATE INDEX license_requests_product_id_idx ON license_requests (product_id);

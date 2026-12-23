-- ЛР9. Схема PostgreSQL: система учёта заявок на лицензии ПО
-- Тема №26 «Лицензия на программу» · Ефимов Александр · ТРИС-2-23
-- Повторный запуск: DROP ... IF EXISTS CASCADE в начале — только для учебного пересоздания схемы.

DROP TABLE IF EXISTS license_requests CASCADE;
DROP TABLE IF EXISTS software_products CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- Пользователи: преподаватель (создаёт/назначает), администратор ПО (исполнитель), руководитель (смотрит).
CREATE TABLE users (
    id       integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    login    text NOT NULL UNIQUE,
    full_name text NOT NULL,
    role     text NOT NULL CHECK (role IN ('Teacher', 'SoftwareAdmin', 'Manager'))
);

-- Справочник программных продуктов (аналог «участков» из примера курса).
CREATE TABLE software_products (
    id   integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name text NOT NULL UNIQUE
);

-- Главный объект: заявка на лицензию. Название продукта НЕ дублируется текстом (3НФ) — только FK product_id.
CREATE TABLE license_requests (
    id                  integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    number              text NOT NULL UNIQUE,              -- человеческий номер «ЗЛ-101», не замена id
    title               text NOT NULL,
    description         text NOT NULL,
    product_id          integer NOT NULL REFERENCES software_products (id),
    status              text NOT NULL CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_at          timestamptz NOT NULL DEFAULT now(),
    created_by_user_id  integer NOT NULL REFERENCES users (id),
    assignee_user_id    integer NULL REFERENCES users (id) -- NULL: новая заявка ещё не назначена
);

-- Индекс по статусу: ускоряет фильтр списка по статусу (например, «все New»).
CREATE INDEX license_requests_status_idx ON license_requests (status);
-- Индекс по внешнему ключу справочника: ускоряет выборку заявок конкретного продукта.
CREATE INDEX license_requests_product_id_idx ON license_requests (product_id);

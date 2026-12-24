-- ЛР9/ЛР11. Учебные данные: пользователи (пароли — хэш PBKDF2 от 'Passw0rd!', НЕ исходный текст),
-- 2 продукта, заявки во всех ЧЕТЫРЁХ статусах. Столбец password_hash добавлен миграцией ЛР11.
-- Ревью 9.3: сначала справочники roles и request_statuses, затем ссылки на них по коду.

INSERT INTO roles (code, name_ru) VALUES
  ('Teacher',       'Преподаватель'),
  ('SoftwareAdmin', 'Администратор ПО'),
  ('Manager',       'Руководитель')
  ON CONFLICT (code) DO NOTHING;

INSERT INTO request_statuses (code, name_ru) VALUES
  ('New',        'Новая'),
  ('InProgress', 'В работе'),
  ('Closed',     'Закрыта'),
  ('Cancelled',  'Отменена')
  ON CONFLICT (code) DO NOTHING;

INSERT INTO users (login, full_name, role, password_hash) VALUES
  ('teacher1',  'Ефимов Александр',  'Teacher',       '100000.g908OR6nXBGua9rwHtKf9Q==.NpqSeE0g6V5F0cLGfbEyso5XJ/u+zeLxuQuxSMdaAfw='),
  ('admin1',    'Петров Дмитрий',    'SoftwareAdmin', '100000.6Vnvk3P2XXIoIAjW7jJKDA==.JMNb/B/SCukK/uP8HdQ+cfqUSfFgyzpk9NDhwa2nQEk='),
  ('admin2',    'Кузнецов Олег',     'SoftwareAdmin', '100000.Am2kQ6tBAiWxdUUHLCDLng==.5yk6jLpv382KtB0cUBRiM8c/1vSlF/b+SOtLlJYSkMM='),
  ('manager1',  'Сидорова Анна',     'Manager',       '100000.C2T8K6zN0ozYzkZTOfJfeQ==.NhK8iHAklebpPWvxCTYRdqux7/DY/+27rMc7+fxNcwA=');

INSERT INTO software_products (name) VALUES
  ('Microsoft Office'),
  ('MATLAB');

-- Заявки: все четыре статуса; у New исполнитель NULL (не ноль и не пустая строка).
INSERT INTO license_requests (number, title, description, product_id, status, created_at, created_by_user_id, assignee_user_id) VALUES
  ('ЗЛ-101', 'Лицензия MATLAB для кафедры',            'Нужна лицензия для лабораторных работ по моделированию', 2, 'New',        now() - interval '3 days', 1, NULL),
  ('ЗЛ-102', 'Продление лицензии Microsoft Office',    'Истекает лицензия на рабочей станции зав. кафедрой',     1, 'InProgress', now() - interval '2 days', 1, 2),
  ('ЗЛ-103', 'Лицензия AutoCAD для дипломников',       'Требуется лицензия в компьютерный класс дипломного про', 1, 'Closed',     now() - interval '5 days', 1, 2),
  ('ЗЛ-104', 'Лицензия MATLAB для нового преподавателя','Новый сотрудник, нужен доступ к MATLAB',                 2, 'Cancelled',  now() - interval '1 day',  1, NULL);

-- Проверка целостности: вставка несуществующего статуса 'Done' должна ОТКЛОНИТЬСЯ
-- внешним ключом на request_statuses (ревью 9.3: FK вместо CHECK).
-- INSERT INTO license_requests (number, title, description, product_id, status, created_by_user_id)
-- VALUES ('ЗЛ-105', 'Проверка ограничения', 'Строка со статусом Done должна быть отклонена', 1, 'Done', 1);

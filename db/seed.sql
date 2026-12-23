-- ЛР9. Учебные данные: 3 пользователя (по ролям), 2 продукта, заявки во всех ЧЕТЫРЁХ статусах.

INSERT INTO users (login, full_name, role) VALUES
  ('teacher1',  'Ефимов Александр',  'Teacher'),
  ('admin1',    'Петров Дмитрий',    'SoftwareAdmin'),
  ('manager1',  'Сидорова Анна',     'Manager');

INSERT INTO software_products (name) VALUES
  ('Microsoft Office'),
  ('MATLAB');

-- Заявки: все четыре статуса; у New исполнитель NULL (не ноль и не пустая строка).
INSERT INTO license_requests (number, title, description, product_id, status, created_at, created_by_user_id, assignee_user_id) VALUES
  ('ЗЛ-101', 'Лицензия MATLAB для кафедры',            'Нужна лицензия для лабораторных работ по моделированию', 2, 'New',        now() - interval '3 days', 1, NULL),
  ('ЗЛ-102', 'Продление лицензии Microsoft Office',    'Истекает лицензия на рабочей станции зав. кафедрой',     1, 'InProgress', now() - interval '2 days', 1, 2),
  ('ЗЛ-103', 'Лицензия AutoCAD для дипломников',       'Требуется лицензия в компьютерный класс дипломного про', 1, 'Closed',     now() - interval '5 days', 1, 2),
  ('ЗЛ-104', 'Лицензия MATLAB для нового преподавателя','Новый сотрудник, нужен доступ к MATLAB',                 2, 'Cancelled',  now() - interval '1 day',  1, NULL);

-- Проверка CHECK: вставка статуса Done должна ОТКЛОНИТЬСЯ ограничением.
-- Раскомментируйте для демонстрации отказа (в рабочем seed оставляем закомментированной):
-- INSERT INTO license_requests (number, title, description, product_id, status, created_by_user_id)
-- VALUES ('ЗЛ-105', 'Проверка ограничения', 'Строка со статусом Done должна быть отклонена', 1, 'Done', 1);

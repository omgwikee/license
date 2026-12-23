-- ЛР9. Обязательные запросы.

-- 1. Фильтр и сортировка: все новые заявки, свежие сверху.
SELECT number, title, status, created_at
FROM license_requests
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. JOIN: номер и тема заявки + НАЗВАНИЕ продукта из справочника (не только product_id).
SELECT l.number, l.title, p.name AS product_name, l.status
FROM license_requests AS l
JOIN software_products AS p ON p.id = l.product_id
ORDER BY l.created_at DESC;

-- 3. GROUP BY: сводка по статусам — вид «руководителя» из ЛР1 (все четыре группы: New=1, InProgress=1, Closed=1, Cancelled=1).
SELECT status, COUNT(*) AS count
FROM license_requests
GROUP BY status
ORDER BY status;

-- 4. JOIN + GROUP BY: сколько заявок на каждый программный продукт.
SELECT p.name AS product_name, COUNT(l.id) AS requests_count
FROM software_products AS p
LEFT JOIN license_requests AS l ON l.product_id = p.id
GROUP BY p.name
ORDER BY requests_count DESC;

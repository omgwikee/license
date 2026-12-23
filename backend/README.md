
Вход и права (ЛР11)

Способ входа: JWT (один способ, без cookie). Получение токена:

    POST http://localhost:5000/api/auth/login
    { "login": "teacher1", "password": "Passw0rd!" }

Токен передаётся в заголовке Authorization: Bearer <token>. В Swagger — кнопка Authorize. Учебные учётки (пароли в БД хранятся хэшем PBKDF2, не текстом): teacher1 — создаёт и назначает; admin1, admin2 — администраторы ПО (меняют статус только своих); manager1 — смотрит. Матрица ролей: docs/role-matrix.md. Без входа POST/GET дают 401, чужие действия — 403. Пользовательский текст (описание) выводится во Vue только через {{ }}, не через v-html. Секрет подписи JWT — в user-secrets (Jwt:Key), не в Git.

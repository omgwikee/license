# Модель данных. ЛР2

Тема №26 — «Лицензия на программу» · Ефимов Александр · ТРИС-2-23

Связанные документы: `/docs/lab-01-requirements.md`, `/docs/api-contract.md`, `/docs/requirements-matrix.md`, `/docs/architecture.md`

## Словарь проекта (соответствие терминов курса)

| Термин курса              | Термин моей темы                                    |
| ------------------------- | --------------------------------------------------- |
| Ticket (заявка)           | **LicenseRequest** — заявка на лицензию             |
| Site (участок)            | **SoftwareProduct** — программный продукт           |
| siteId                    | **productId**                                       |
| User (пользователь)       | **User** — преподаватель / администратор ПО / руководитель |

Далее во всех документах, в Vue, C# и SQL используется только один термин: `LicenseRequest`, `SoftwareProduct`, `productId`.

## Сущности

### 1. LicenseRequest — заявка на лицензию (главный объект)

| Поле              | Тип             | Описание                                                        |
| ----------------- | --------------- | --------------------------------------------------------------- |
| `id`              | int, **PK**     | машинный первичный ключ, используется в адресе `/api/license-requests/17` |
| `number`          | string          | человеческий номер («ЗЛ-104»), не замена `id`                   |
| `title`           | string(5–80)    | заголовок заявки                                                |
| `description`     | string(10–500)  | описание потребности                                            |
| `status`          | string          | `New` / `InProgress` / `Closed` / `Cancelled`                   |
| `productId`       | int, **FK** → SoftwareProduct.id | ссылка на программный продукт из справочника   |
| `createdByUserId` | int, **FK** → User.id          | кто создал заявку (преподаватель)               |
| `assigneeUserId`  | int, **FK** → User.id, nullable | администратор ПО; **при создании может быть пустым** |

### 2. SoftwareProduct — программный продукт (справочник)

| Поле    | Тип         | Описание                                    |
| ------- | ----------- | ------------------------------------------- |
| `id`    | int, **PK** | машинный первичный ключ                     |
| `name`  | string      | название продукта («Microsoft Office», «MATLAB») |

### 3. User — пользователь

| Поле     | Тип         | Описание                                            |
| -------- | ----------- | --------------------------------------------------- |
| `id`     | int, **PK** | машинный первичный ключ (фамилия ключом не бывает)  |
| `login`  | string      | логин для входа                                     |
| `fullName` | string    | имя (отображается в списке заявок)                  |
| `role`   | string      | `Teacher` / `SoftwareAdmin` / `Manager`             |

## ER-диаграмма

```mermaid
erDiagram
    SOFTWAREPRODUCT ||--o{ LICENSEREQUEST : "один продукт — много заявок"
    USER ||--o{ LICENSEREQUEST : "создал (createdByUserId)"
    USER |o--o{ LICENSEREQUEST : "исполнитель (assigneeUserId)"

    SOFTWAREPRODUCT {
        int id PK
        string name
    }
    LICENSEREQUEST {
        int id PK
        string number
        string title
        string description
        string status
        int productId FK
        int createdByUserId FK
        int assigneeUserId FK "nullable"
    }
    USER {
        int id PK
        string login
        string fullName
        string role
    }
```

Связи словами:

* один программный продукт — **много** заявок (1:N через `productId`);
* один пользователь **создал** много заявок (1:N через `createdByUserId`);
* один пользователь может быть **исполнителем** многих заявок (1:N через `assigneeUserId`);
* у новой заявки исполнитель **может отсутствовать** (`assigneeUserId` nullable, 0..1).

## Проверка третьей нормальной формы (3НФ)

Название программного продукта хранится в сущности `SoftwareProduct` **один раз**. `LicenseRequest` содержит только внешний ключ `productId`. При переименовании продукта меняется одна строка справочника, поэтому текст названия не дублируется в каждой заявке. Полей вида `productName` внутри `LicenseRequest` нет — это и есть проверка 3НФ для курса.

Аналогично для пользователя: ФИО хранится в `User` один раз, в заявке — только `createdByUserId` и `assigneeUserId`.

## Статусы заявки

Коды статусов в API и БД (не меняются): `New`, `InProgress`, `Closed`, `Cancelled`. На экране: «Новая», «В работе», «Выполнена», «Отменена».

Правила переходов:

* `New → InProgress` — только назначенный исполнитель (администратор ПО), начинает работу;
* `InProgress → Closed` — только назначенный исполнитель, после завершения обработки;
* `New → Cancelled` — отмена заявки (строка не удаляется, DELETE в системе нет).

Отмена — это статус `Cancelled`, а не удаление строки из базы.

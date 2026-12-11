# NextSpoteeq — Backend API

---
## 🗺️ Зміст (головне рішення — `NextSpoteeq`)
* [👥 Команда та розподіл ролей](#-команда-та-розподіл-ролей)
* [🛠️ Технологічний стек](#️-технологічний-стек)
* [📌 Архітектура та структура проєктів](#-архітектура-та-структура-проєктів)
* [🔗 Залежності між проєктами](#-залежності-між-проєктами)
* [🗂️ Простори імен (Namespaces)](#️-простори-імен-namespaces)
* [🧩 Основні сутності та доменна модель](#-основні-сутності-та-доменна-модель)
* [🌿 Правила роботи з Git (Workflow команди)](#-правила-роботи-з-git-workflow-команди)
* [⚙️ Швидкий старт та запуск локально](#️-швидкий-старт-та-запуск-локально)

---

Серверна частина (REST API) командного проєкту **NextSpoteeq**, розроблена на базі **.NET 10, C# та Entity Framework Core** для взаємодії з клієнтським застосунком.

---

## 👥 Команда та розподіл ролей

* **Лев (Owner / Backend Developer)**
* **Тимофей (Backend Developer)**
* **Влад (Team Lead / Code Reviewer & Fullstack)** 
* **Назар та Гліб (Frontend Developers)** 

---

## 🛠️ Технологічний стек (Оновиться через деякий час)

* **Платформа та мова:** .NET 10.0 (LTS), C# 14
* **Веб-фреймворк:** ASP.NET Core Web API
* **База даних та ORM:** Entity Framework Core (Code-First, Migrations)
* **Валідація та мапінг:** FluentValidation, Global Validation Filters
* **Документація API:** Swagger / OpenAPI
* **Тестування:** xUnit, Moq / NSubstitute, `WebApplicationFactory` (Unit & Integration tests)

---

## 📌 Архітектура та структура проєктів

### 🏛️ Ключові принципи та патерни проєктування
* **Розділення відповідальності (SoC) та Dependency Injection (DI):** Кожен шар виконує строго свою задачу, а всі залежності прокидаються через вбудований DI-контейнер ASP.NET Core.
* **Принцип CQRS (Command Query Responsibility Segregation):** Логіка роботи з даними розділена на **Commands** (зміна стану: `Create`, `Update`, `Delete`) та **Queries** (читання даних: `GetById`, `GetAll` із використанням `.AsNoTracking()` для максимальної швидкодії). Це дозволяє двом бекенд-розробникам працювати паралельно над різними хендлерами/сервісами без конфліктів у спільних файлах.

### 📂 Структура рішення `NextSpoteeq.sln` (4 проєкти)
розбите на **4 логічні проєкти** для чіткого розділення відповідальності:

1. **[`NextSpoteeq.Server`](./NextSpoteeq.Server)** *(ASP.NET Core Web API)*
   * Точка входу в застосунок (`Program.cs`), налаштування DI-контейнера, CORS для React-клієнта, Swagger та авторизації (JWT).
   * Містить контролери (або Minimal API / CQRS-хендлери), сервіси бізнес-логіки, глобальні фільтри валідації та Middleware для обробки винятків.
2. **[`NextSpoteeq.Data`](./NextSpoteeq.Data)** *(Class Library)*
   * Слой доступу до даних: `AppDbContext`, конфігурації таблиць (Fluent API), сутності бази даних (`Entities`), репозиторії та міграції **Entity Framework Core**.
3. **[`NextSpoteeq.Shared`](./NextSpoteeq.Shared)** *(Class Library)*
   * Спільні контракти для обміну даними з клієнтом та між шарами: моделі запитів та відповідей (`DTOs` / `Contracts`), перечисления (`Enums`), правила валідації (`Validators`) та обгортки для пагінації/помилок.
4. **[`NextSpoteeq.Tests`](./NextSpoteeq.Tests)** *(xUnit Test Project)*
   * Єдиний тестовий проєкт, розділений на дві директорії:
     * `Unit/` — швидкі ізольовані юніт-тести для сервісів, валідаторів та бізнес-правил.
     * `Integration/` — інтеграційні тести контролерів та реальних HTTP-запитів із використанням тестової бази даних.

---

## 🔗 Залежності між проєктами

Напрямок посилань (**Project References**) суворо односторонній (зверху вниз, без циклічних залежностей):

```mermaid
flowchart TD
    Server["🌐 NextSpoteeq.Server\n(Web API / Controllers / Services)"]
    Data["🗄️ NextSpoteeq.Data\n(EF Core / DbContext / Entities)"]
    Shared["📦 NextSpoteeq.Shared\n(DTOs / Enums / Validators)"]
    Tests["🧪 NextSpoteeq.Tests\n(xUnit: Unit & Integration)"]

    Server -->|Project Reference| Data
    Server -->|Project Reference| Shared
    Data -->|Project Reference| Shared

    Tests -.->|Tests| Server
    Tests -.->|Tests| Data
    Tests -.->|Tests| Shared

    style Server fill:#1f6feb,stroke:#58a6ff,color:#fff
    style Data fill:#238636,stroke:#3fb950,color:#fff
    style Shared fill:#8957e5,stroke:#a371f7,color:#fff
    style Tests fill:#d29922,stroke:#e3b341,color:#fff
```


* **`NextSpoteeq.Server`** посилається на `NextSpoteeq.Data` та `NextSpoteeq.Shared`.
* **`NextSpoteeq.Data`** посилається лише на `NextSpoteeq.Shared`.
* **`NextSpoteeq.Shared`** є повністю незалежним модулем.
* **`NextSpoteeq.Tests`** посилається на всі три основні проєкти.

---

## 🗂️ Простори імен (Namespaces)
*(Розділ буде доповнюватися в міру розвитку проєкту)*

> Замість `<Сутність>` підставляється назва конкретного модуля (наприклад: `User`, `Spot` тощо).

### Проєкт [`NextSpoteeq.Server`](./NextSpoteeq.Server):

### Проєкт [`NextSpoteeq.Data`](./NextSpoteeq.Data):

### Проєкт [`NextSpoteeq.Shared`](./NextSpoteeq.Shared):

### Проєкт [`NextSpoteeq.Tests`](./NextSpoteeq.Tests):

---

## 🧩 Основні сутності
*(Розділ буде доповнюватися в міру затвердження фінальної схеми БД)*

---

## 🌿 Правила роботи з Git (Workflow команди)

Ми працюємо за моделлю **Trunk-Based Development** (робота від гілки `main` через короткоживучі тематичні гілки та Pull Request'и).

### 1. Правила іменування гілок
Перед початком кожної задачі з Trello створюється нова гілка від актуального `main` у форматі **`тип/короткий-опис`** (тільки нижній регістр, слова через дефіс):
* `feat/<назва>` — розробка нового функціоналу чи ендпоінту (напр., `feat/user-auth`, `feat/spots-crud`).
* `fix/<назва>` — виправлення багів (напр., `fix/cors-policy`, `fix/db-migration`).
* `refactor/<назва>` — рефакторинг коду без зміни поведінки (напр., `refactor/spot-service`).
* `test/<назва>` — додавання юніт або інтеграційних тестів (напр., `test/auth-service-tests`).
* `chore/<назва>` — налаштування проєкту, пакети, конфіги (напр., `chore/init-solution`, `chore/ef-setup`).

### 2. Формат комітів (Conventional Commits)
Усі коміти пишуться за стандартом **`тип(модуль): опис`**, де у дужках вказується назва модуля/сутності (а не префікс гілки):
* `feat(auth): add JWT token generation and login endpoint`
* `feat(data): create AppDbContext and initial User entity`
* `fix(spots): resolve null reference when filtering by category`
* `test(auth): add unit tests for password hashing`
* `chore(setup): configure CORS for React frontend`
* `docs(readme): update project namespaces and entity list`

### 3. Pull Requests та прямі коміти в `main`
1. **Робота з кодом (через гілки та PR):** Увесь функціонал, виправлення багів, рефакторинг та тести розробляються в окремих гілках і потрапляють у `main` **виключно через Pull Request**.
2. **Винятки для прямого пушу в `main`:** Оновлення документації (`docs(readme): ...`), редагування `.gitignore` або дрібні технічні правки, які **не зачіпають компіляцію коду**, дозволяється комітити та пушити напряму в `main` без створення нової гілки та Pull Request.
3. **Перевірка та злиття PR:** Після завершення задачі розробник оновлює свою гілку з `main`, перевіряє, що проєкт компілюється і тести проходять (`dotnet test`), після чого відкриває **Pull Request у `main`**. Перевірити (**Approve**) та влити код (**Merge pull request**) може **будь-який вільний учасник команди** (бажано напарник по напрямку або тимлід).
4. **Очищення гілок:** Після успішного злиття PR робоча гілка видаляється.

### 4. Робота з міграціями EF Core та секретами
* **Секрети:** Рядки підключення до віддаленої БД та JWT-ключі не комітяться в `appsettings.json` або можуть бути mock даними.
* **Міграції:** Якщо один із розробників змінює моделі в `NextSpoteeq.Data` та створює міграцію, він попереджає команду в чаті та пріоритетно вливає свій PR, щоб уникнути конфліктів у `AppDbContextModelSnapshot`.

---

## ⚙️ Швидкий старт та запуск локально

1. **Клонувати репозиторій:**
   ```bash
   git clone https://github.com
   cd nextspoteeq-backend
   ```
2. **Відновити NuGet-пакети:**
   ```bash
   dotnet restore
   ```
3. **Застосувати міграції до локальної БД:**
   ```bash
   dotnet ef database update --project NextSpoteeq.Data --startup-project NextSpoteeq.Server
   ```
4. **Запустити сервер:**
   ```bash
   dotnet run --project NextSpoteeq.Server
   ```
   Після запуску документація **Swagger UI** буде доступна за адресою `https://localhost:<port>/swagger/index.html`.





## База даних

[`docs/database/schema.sql`](./docs/database/schema.sql) описує початкову схему PostgreSQL для NextSpoteeq. Це SQL-скрипт для створення схеми в порожній базі даних. Він запускається окремо від EF Core.

- **Користувачі та вподобання.** `users` зберігає ім’я користувача, email, хеш пароля та вибрану тему. Email унікальний незалежно від регістру. `liked_tracks` пов’язує користувачів з уподобаними треками.
- **Музичний каталог.** `artists`, `albums`, `tracks` і `genres` описують виконавців, альбоми, треки та жанри. Трек може існувати без альбому, а `track_artists` дає змогу вказати кількох виконавців для одного треку. Розширення `pg_trgm` та GIN-індекс підтримують пошук за частиною назви треку.
- **Плейлисти.** `playlists` зберігає власника, назву та ознаку публічності. `playlist_tracks` задає порядок треків. У межах одного плейлиста кожна позиція унікальна, а один трек можна додати лише один раз.
- **Подкасти.** `podcasts` зберігає назву, автора та опис подкасту. `podcast_episodes` зберігає його випуски, їхню тривалість і посилання на аудіо.

Аудіофайли зберігаються окремо. У базі є лише посилання на них.

### Створення схеми

Створіть порожню базу `nextspoteeq` і виконайте команду з кореня репозиторію. Для запуску потрібен `psql`, а в базі має бути доступне розширення `pg_trgm`.

```bash
psql --dbname=nextspoteeq --set=ON_ERROR_STOP=1 --file=docs/database/schema.sql
```

Скрипт розрахований на початкове створення таблиць. Виконання перевірено на PostgreSQL 17.5 через PGlite.

### Тести SQL-схеми

Створіть окрему порожню тестову базу. З кореня репозиторію виконайте:

```bash
createdb nextspoteeq_test
psql --dbname=nextspoteeq_test --set=ON_ERROR_STOP=1 --file=docs/database/schema.sql --file=docs/database/schema.test.sql
```

Тест додає пробні записи та перевіряє зв’язки між таблицями, обмеження і правила видалення. Успішний запуск виводить три повідомлення `PASS` і виконує `ROLLBACK`, щоб прибрати тестові записи. Якщо перевірка не проходить, `psql` завершується з помилкою. Для повторного запуску в тій самій базі передайте лише `--file=docs/database/schema.test.sql`.

### Видалення пов’язаних записів

Видалення альбому також видаляє його треки та прибирає їх із плейлистів і вподобань. Треки без альбому зберігаються. Видалення подкасту видаляє всі його випуски.

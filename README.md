# NextSpoteeq — Backend API

Серверна частина (**REST API**) командного музичного застосунку **NextSpoteeq** (аналог Spotify), розроблена на базі **.NET 10, C# 14, ASP.NET Core Web API, PostgreSQL та Entity Framework Core**.

> 🌐 **Репозиторій фронтенду (React + TypeScript):** [NazarPliushch981/React_Frontend](https://github.com/NazarPliushch981/React_Frontend)

---

## 🗺️ Зміст

* [👥 Команда та розподіл ролей](#-команда-та-розподіл-ролей)
* [🛠️ Технологічний стек](#️-технологічний-стек)
* [📌 Архітектура та структура проєктів](#-архітектура-та-структура-проєктів)
* [🔗 Залежності між проєктами](#-залежності-між-проєктами)
* [🗂️ Простори імен (Namespaces)](#️-простори-імен-namespaces)
* [🧩 Основні сутності та доменна модель](#-основні-сутності-та-доменна-модель)
* [📡 Основні API ендпоінти](#-основні-api-ендпоінти)
* [🌿 Правила роботи з Git (Workflow команди)](#-правила-роботи-з-git-workflow-команди)
* [⚙️ Швидкий старт та запуск локально](#️-швидкий-старт-та-запуск-локально)

---

## 👥 Команда та розподіл ролей

* **Лев** — *Owner / Backend Developer* — [@NightFuryL](https://github.com/NightFuryL)
* **Тимофей** — *Backend Developer* — [@MonsastyrskyiT](https://github.com/MonsastyrskyiT)
* **Влад** — *Team Lead / Code Reviewer & Fullstack* — [@Drull2000](https://github.com/Drull2000)
* **Назар** — *Frontend Developer* — [@NazarPliushch981](https://github.com/NazarPliushch981)
* **Гліб** — *Frontend Developer* — [@Iam5344](https://github.com/Iam5344)

---

## 🛠️ Технологічний стек

* **Платформа та мова:** .NET 10.0, C# 14
* **Веб-фреймворк:** ASP.NET Core Web API (Controllers)
* **База даних та ORM:** PostgreSQL + Entity Framework Core 10 (`Npgsql`, Code-First, `IEntityTypeConfiguration<T>`, Migrations, `pg_trgm` GIN-індекс для пошуку)
* **Архітектура та CQRS:** MediatR (`ISender`, `ValidationBehavior`, `LoggingBehavior`)
* **Валідація та мапінг:** FluentValidation, AutoMapper (`MappingProfile`, `ProjectTo<T>`)
* **Безпека:** JWT Bearer Authentication (`IOptions<JwtOptions>` + `ValidateOnStart`), хешування паролів (`PasswordHasher<User>`)
* **Обробка помилок та логування:** `GlobalExceptionHandler` (`IExceptionHandler` + RFC 7807 `ProblemDetails`), Serilog (Console + File)
* **Документація API:** Swashbuckle (Swagger UI з Bearer JWT) + `Microsoft.AspNetCore.OpenApi`
* **Тестування:** xUnit, Moq, `WebApplicationFactory<Program>` (Unit & Integration tests)

---

## 📌 Архітектура та структура проєктів

### 🏛️ Ключові принципи та патерни проєктування
* **Розділення відповідальності (SoC) та Dependency Injection (DI):** Кожен шар виконує строго свою задачу, а всі залежності прокидаються через вбудований DI-контейнер ASP.NET Core.
* **CQRS + Vertical Slice (MediatR):** Логіка роботи з даними розділена на **Commands** (зміна стану: реєстрація, вхід, оновлення налаштувань) та **Queries** (читання даних із `.AsNoTracking()` та AutoMapper `.ProjectTo<T>()`). Це дозволяє двом бекенд-розробникам працювати паралельно над різними модулями без конфліктів у спільних файлах.
* **Pipeline Behaviors та централізована обробка помилок:** Автоматична валідація запитів (`ValidationBehavior`), логування продуктивності (`LoggingBehavior`) та єдиний формат помилок через `GlobalExceptionHandler` (`ProblemDetails`).

### 📂 Структура рішення `NextSpoteeqBackend.slnx` (4 проєкти)

Рішення розбите на **4 логічні проєкти** для чіткого розділення відповідальності:

1. **[`NextSpoteeq.Server`](./NextSpoteeq.Server)** *(ASP.NET Core Web API)*
   * Точка входу в застосунок (`Program.cs`), налаштування DI-контейнера, CORS для React-клієнта (`ExposedHeaders` для Range-стрімінгу), Swagger (Bearer), Serilog та JWT-авторизації.
   * Містить контролери (`Controllers/`), CQRS-модулі (`Features/`), профілі `AutoMapper` (`Mapping/`) та прикладні сервіси (`Services/`, включно зі стрімінгом аудіо та JWT).
2. **[`NextSpoteeq.Data`](./NextSpoteeq.Data)** *(Class Library)*
   * Шар доступу до даних: `NextSpoteeqDbContext`, конфігурації таблиць (`Configurations/` через `IEntityTypeConfiguration<T>`), сутності БД (`Entities/`) та міграції **Entity Framework Core** (`Migrations/`).
3. **[`NextSpoteeq.Shared`](./NextSpoteeq.Shared)** *(Class Library)*
   * Спільні контракти для обміну даними з клієнтом та між шарами: моделі запитів і відповідей (`DTOs/`) та спільні моделі пагінації (`Common/PageResponse<T>`, `PaginationQuery`).
4. **[`NextSpoteeq.Tests`](./NextSpoteeq.Tests)** *(xUnit Test Project)*
   * Єдиний тестовий проєкт, розділений на директорії:
     * `Unit/` — швидкі ізольовані юніт-тести для контролерів, валідаторів та сервісів (`xUnit` + `Moq`).
     * `Integration/` — інтеграційні тести HTTP-ендпоінтів через `WebApplicationFactory<Program>` + тести міграцій PostgreSQL (`DatabaseMigrationTests`).

---

## 🔗 Залежності між проєктами

Напрямок посилань (**Project References**) суворо односторонній (зверху вниз, без циклічних залежностей):

```mermaid
flowchart TD
    Server["🌐 NextSpoteeq.Server\n(Web API / Controllers / Features / Services)"]
    Data["🗄️ NextSpoteeq.Data\n(EF Core / NextSpoteeqDbContext / Entities)"]
    Shared["📦 NextSpoteeq.Shared\n(DTOs / Common)"]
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

### Проєкт [`NextSpoteeq.Server`](./NextSpoteeq.Server)
* `NextSpoteeq.Server` — точка входу (`Program`).
* `NextSpoteeq.Server.Controllers` — REST API контролери (`AuthController`, `UserSettingsController`, `SearchController`, `GenreController`, `HomeController`, `TrackStreamController`, `PodcastController`, `EpisodeController`, а також контролери каталогу).
* `NextSpoteeq.Server.Features.<Модуль>.Command.<Дія>` — CQRS-команди, хендлери та валідатори (`Auth`, `UserSettings` тощо).
* `NextSpoteeq.Server.Features.<Модуль>.Query.<Дія>` — CQRS-запити, хендлери та валідатори (`Audio`, `Auth`, `Episode`, `Genre`, `Home`, `Podcast`, `Search`, `UserSettings`).
* `NextSpoteeq.Server.Features.Common.*` — `Behavior` (`LoggingBehavior`, `ValidationBehavior`), `Exceptions` (`GlobalExceptionHandler`), `Options` (`JwtOptions`).
* `NextSpoteeq.Server.Mapping` — `MappingProfile` (AutoMapper).
* `NextSpoteeq.Server.Services` та `NextSpoteeq.Server.Services.Audio` — `JwtTokenService`, `LocalAudioStorageService`.

### Проєкт [`NextSpoteeq.Data`](./NextSpoteeq.Data)
* `NextSpoteeq.Data` — `NextSpoteeqDbContext`.
* `NextSpoteeq.Data.Entities` — доменні сутності бази даних.
* `NextSpoteeq.Data.Configurations` — Fluent API конфігурації (`IEntityTypeConfiguration<T>`).
* `NextSpoteeq.Data.Migrations` — міграції EF Core для PostgreSQL.

### Проєкт [`NextSpoteeq.Shared`](./NextSpoteeq.Shared)
* `NextSpoteeq.Shared.Common` — `PageResponse<T>`, `PaginationQuery`.
* `NextSpoteeq.Shared.DTOs.<Модуль>` — контракти запитів і відповідей (`Auth`, `Genre`, `Home`, `Podcast`, `Search`, `UserSettings` тощо).

### Проєкт [`NextSpoteeq.Tests`](./NextSpoteeq.Tests)
* `NextSpoteeq.Tests` — тести схеми та міграцій (`DatabaseMigrationTests`).
* `NextSpoteeq.Tests.Unit` — модульні тести контролерів, сервісів і валідаторів.
* `NextSpoteeq.Tests.Integration` — інтеграційні тести через `ApiWebApplicationFactory`.

---

## 🧩 Основні сутності та доменна модель

База даних **PostgreSQL** складається з **11 сутностей**:

| Сутність | Таблиця | Призначення та ключові поля |
|---|---|---|
| `User` | `users` | Користувач платформи (`Id`, `Username`, `Email`, `PasswordHash`, `Theme`, `Volume`, `CreatedAt`) |
| `Artist` | `artists` | Виконавець (`Id`, `Name`, `Bio`, `ImageUrl`) |
| `Album` | `albums` | Альбом виконавця (`Id`, `ArtistId`, `Title`, `ReleaseDate`, `CoverUrl`) |
| `Genre` | `genres` | Музичний жанр (`Id`, `Name`) |
| `Track` | `tracks` | Аудіотрек (`Id`, `AlbumId`, `GenreId`, `Title`, `DurationSeconds`, `TrackNumber`, `AudioUrl`) |
| `TrackArtist` | `track_artists` | Зв’язок багато-до-багатьох між треками та виконавцями (`TrackId`, `ArtistId`, роль) |
| `Playlist` | `playlists` | Користувацький плейлист (`Id`, `UserId`, `Title`, ...) |
| `PlaylistTrack` | `playlist_tracks` | Треки в плейлисті з порядковою позицією (`PlaylistId`, `TrackId`, `Position`) |
| `LikedTrack` | `liked_tracks` | Улюблені треки користувача (`UserId`, `TrackId`) |
| `Podcast` | `podcasts` | Подкаст (`Id`, `Title`, `Author`, `Description`) |
| `PodcastEpisode` | `podcast_episodes` | Епізод подкасту (`Id`, `PodcastId`, `Title`, `PublishedAt`, `DurationSeconds`, `AudioUrl`) |

---

## 📡 Основні API ендпоінти

| Модуль | Метод та маршрут | Опис | Авторизація |
|---|---|---|---|
| **Auth** | `POST /api/auth/register` | Реєстрація користувача та видача JWT | Public |
| **Auth** | `POST /api/auth/login` | Вхід користувача та видача JWT | Public |
| **Auth** | `GET /api/auth/me` | Профіль поточного користувача | `Bearer JWT` |
| **Settings** | `GET /api/user/settings` | Отримати налаштування (`theme`, `volume`) | `Bearer JWT` |
| **Settings** | `PUT /api/user/settings` | Оновити тему (`dark`/`light`) та гучність (`0..100`) | `Bearer JWT` |
| **Streaming** | `GET /api/track/{id}/stream` | Стрімінг треку частинами (`206 Partial Content`, HTTP Range) | Public |
| **Search** | `GET /api/search` | Пошук треків, альбомів і виконавців (`q`, `genre`, `artist`, пагінація) | Public |
| **Catalog** | `GET /api/tracks`, `/api/albums`, `/api/artists` | Каталог треків, альбомів та виконавців | Public |
| **Genres** | `GET /api/genre`, `GET /api/genre/{id}` | Список жанрів та жанр за ID | Public |
| **Home** | `GET /api/home/new-releases`, `/recommendations` | Нові релізи та рекомендовані треки | Public |
| **Podcasts** | `GET /api/podcast`, `/{id}`, `/{id}/episodes` | Список подкастів, деталі та епізоди з пагінацією | Public |
| **Episodes** | `GET /api/episode/{id}`, `/{id}/stream` | Метадані епізоду та аудіо-стрімінг частинами (`206`) | Public |

---

## 🌿 Правила роботи з Git (Workflow команди)

Ми працюємо за моделлю **Trunk-Based Development** (робота від гілки `main` через короткоживучі тематичні гілки та Pull Request'и).

### 1. Правила іменування гілок
Перед початком кожної задачі з Trello створюється нова гілка від актуального `main` у форматі **`тип/короткий-опис`** (тільки нижній регістр, слова через дефіс):
* `feat/<назва>` — розробка нового функціоналу чи ендпоінту (напр., `feat/user-auth`, `feat/audio-streaming`).
* `fix/<назва>` — виправлення багів (напр., `fix/cors-policy`, `fix/db-migration`).
* `refactor/<назва>` — рефакторинг коду без зміни поведінки (напр., `refactor/search-handler`).
* `test/<назва>` — додавання юніт або інтеграційних тестів (напр., `test/auth-service-tests`).
* `chore/<назва>` — налаштування проєкту, пакети, конфіги (напр., `chore/init-server-and-db`).

### 2. Формат комітів (Conventional Commits)
Усі коміти пишуться за стандартом **`тип(модуль): опис`**, де у дужках вказується назва модуля/сутності (а не префікс гілки):
* `feat(auth): add jwt token generation and login endpoint`
* `feat(data): add volume column to user entity and ef core migration`
* `feat(audio): implement audio file streaming with http range support`
* `fix(search): handle empty query parameters safely`
* `test(podcasts): add unit and integration tests for podcasts and episodes`
* `docs(readme): update team links, stack, namespaces and api endpoints`

### 3. Pull Requests та прямі коміти в `main`
1. **Робота з кодом (через гілки та PR):** Увесь функціонал, виправлення багів, рефакторинг та тести розробляються в окремих гілках і потрапляють у `main` **виключно через Pull Request**.
2. **Винятки для прямого пушу в `main`:** Оновлення документації (`docs(readme): ...`), редагування `.gitignore` або дрібні технічні правки, які **не зачіпають компіляцію коду**, дозволяється комітити та пушити напряму в `main` без створення нової гілки та Pull Request.
3. **Перевірка та злиття PR:** Після завершення задачі розробник оновлює свою гілку з `main`, перевіряє, що проєкт компілюється і тести проходять (`dotnet test`), після чого відкриває **Pull Request у `main`**. Перевірити (**Approve**) та влити код (**Merge pull request**) може **будь-який вільний учасник команди** (бажано напарник по напрямку або тимлід).
4. **Очищення гілок:** Після успішного злиття PR робоча гілка видаляється.

### 4. Робота з міграціями EF Core та секретами
* **Секрети:** Рядки підключення до віддаленої БД та реальні JWT-ключі не комітяться в `appsettings.json` (використовуються локальні/mock значення).
* **Міграції:** Якщо один із розробників змінює моделі в `NextSpoteeq.Data` та створює міграцію, він попереджає команду в чаті та пріоритетно вливає свій PR, щоб уникнути конфліктів у `NextSpoteeqDbContextModelSnapshot`.

---

## ⚙️ Швидкий старт та запуск локально

1. **Клонувати репозиторій:**
   ```bash
   git clone https://github.com/NightFuryL/nextspoteeq-backend.git
   cd nextspoteeq-backend
   ```
2. **Налаштувати підключення до PostgreSQL:**
   Перевірте рядок підключення `ConnectionStrings:NextSpoteeq` у `NextSpoteeq.Server/appsettings.Development.json` (або `appsettings.json`).
3. **Відновити NuGet-пакети:**
   ```bash
   dotnet restore
   ```
4. **Застосувати міграції до локальної БД:**
   ```bash
   dotnet ef database update --project NextSpoteeq.Data --startup-project NextSpoteeq.Server
   ```
5. **Запустити сервер:**
   ```bash
   dotnet run --project NextSpoteeq.Server
   ```
   Після запуску документація **Swagger UI** буде доступна за адресою `https://localhost:<port>/swagger/index.html`.
6. **Запустити тести:**
   ```bash
   dotnet test
   ```

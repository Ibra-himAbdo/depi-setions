# DEPI — Section 1 (SWD5-S1) — Student Map

A guided tour of the **30 sessions** in this section: from C# basics to a layered
ASP.NET Core MVC application with validation, full CRUD, toast notifications,
ASP.NET Core Identity, a service layer with the `Result` pattern, image upload,
cascading dropdowns, a Web API with DTO validation, a layered Web API with
EF Core, repositories, logging and error middleware, an AI chat endpoint with a
unit of work and Mapster, JWT authentication with refresh tokens, an email
service, and paginated search with sorting.

> **Branch:** `Depi-SHR5-SWD5-S1`
> Everything for this section lives here — one folder per session.

## Quick start

```bash
git clone -b Depi-SHR5-SWD5-S1 https://github.com/Ibra-himAbdo/depi-setions.git
cd depi-setions
```

Already cloned? Just switch:

```bash
git fetch origin
git switch Depi-SHR5-SWD5-S1
```

Open the folder you need in Visual Studio / VS Code / Rider, then:

```bash
# console sessions
dotnet run --project "01. Csharp1/Csharp1"

# web sessions
dotnet run --project "17. MVC1/Demo.MVC"
```

## The map

### Part A — C# language (sessions 01–08)

| # | Folder | What you learn |
| - | ------ | -------------- |
| 01 | `01. Csharp1` | C# basics: variables, types, operators, conditions |
| 02 | `02. Csharp2` | Loops, arrays, strings, methods |
| 03 | `03. Csharp3Function` | Functions/methods in depth |
| 04 | `04. Csharp3Function - Copy` | Second take on the same session (review + practice) |
| 05 | `05. CsharpFunction2` | More function practice: parameters, overloading, recursion |
| 06 | `06. OOP1` | Classes, objects, constructors, properties |
| 07 | `07. OOP2` | Inheritance, polymorphism, abstraction, interfaces |
| 08 | `08. MISC_CSharp_1` | Assorted language features you'll meet in real code |

### Part B — Advanced C# (sessions 09–14)

| # | Folder | What you learn |
| - | ------ | -------------- |
| 09 | `09. ReflictionAndExceptionHandling` | Reflection, exception handling, and a plug-in style translator demo (`Refliction`, `Refliction.Lib1`, `TranslationProvider`, `TranslatorProject`) |
| 10 | `10. Generics` | Generic types & methods, plus `Collections` |
| 11 | `11. Delegates` | Delegates, events, callbacks |
| 12 | `12. LINQ` | Query syntax, method syntax, `LINQ` / `LINQP2` with `SampleData` |
| 13 | `13. FromAdoToDapper` | Data access from raw ADO.NET to Dapper |
| 14 | `14. EfCore` | Entity Framework Core + database-first scaffolding (`EfCore_Scaffolding`) |

### Part C — Web & API (sessions 15–30)

| # | Folder | What you learn |
| - | ------ | -------------- |
| 15 | `15. HTML&CSS` | HTML structure, CSS styling, assets in `images/` |
| 16 | `16. JS` | JavaScript basics: DOM, events, functions |
| 17 | `17. MVC1` | ASP.NET Core MVC: controllers, views, routing (`Demo.MVC`) |
| 18 | `18. MVC2` | Views & layouts, tag helpers, ToDo sample (`Demo.View`, `Demo.ToDo`) |
| 19 | `19. MVC3` | Layered MVC: `Demo.DAL` → `Demo.BLL` → `Demo.MVC` with EF Core |
| 20 | `20. MVC4` | Full CRUD for `Departments`, repository in BLL, FluentValidation + date validators, `Edit` view, anti-forgery tokens |
| 21 | `21. MVC5` | Reusable form partials + toast notifications (`hcg-toast`), `TempData`-driven messages, async repository |
| 22 | `22. MVC6` | ASP.NET Core Identity persistence: `AppUser`, `AddIdentityTables` migration, admin user CRUD (`AdminsController`) |
| 23 | `23. MVC7` | Roles + seeding, user ↔ department relation, login/logout (`AccountsController`), role-based authorization, `UserRolesTagHelper` |
| 24 | `24. MVC8` | Service layer (`IDepretmetService`), `Result` / `Error`, `BaseController` error handling, `IFileService` + profile image upload, cascading state/city dropdowns |
| 25 | `25.API` | ASP.NET Core Web API: `TodoItemsController` CRUD, `CreateTodoItemDto` validation, `ApiResponse`, status-code error endpoint, sample `.http` and Bruno requests |
| 26 | `26.API` | Layered API: `Dome.Core` / `Dome.Infrastructure` / `Dome.Services` / `Demo.API`, EF Core + SQL Server, generic repository, two migrations + seeding, exception middleware, Serilog, Scalar, Bruno requests |
| 27 | `27.API` | Unit of work + transaction, Mapster mapping, category + todo item endpoint, AI chat endpoint (Groq), HTTP client factory |
| 28 | `28.API` | JWT authentication: ASP.NET Core Identity, `AppUser`, `Update` migration for Identity tables, `TokenService`, login endpoint, `[Authorize]`, bearer scheme in Scalar, AI tools over the database |
| 29 | `29.API` | Refresh tokens, cancellation tokens through repositories and controllers, MailKit email service with an HTML template, `IEmailService`, `/api/Auth/refresh-token` |
| 30 | `30.API` | Pagination: `Pagination<T>` + `PaginationDetiles`, normalized titles for search, filtering and sorting in `TodoItemRepository`, 10k dummy items seeded in batches, deploy tooling (`dotnet-tools.json`) |

## Session 30 in a nutshell

`30.API` makes the list endpoints ready for large data:

- **Pagination** — `Pagination<T>` carries `PageIndex`, `PageSize`, `Count`, `TotalPages`, `HasNext` / `HasPrevious`; `PaginationDetiles` carries the request (`PageIndex`, `PageSize`, `Search`, `Sort`, `IsCompleted`).
- **Search** — `TodoItem.NormalizedTitle` is stored in upper case; the repository filters on it so search is case-insensitive.
- **Sorting** — `dueAsc`, `dueDesc`, `title`, `createAtAsc`, and newest-first by default.
- **Endpoint** — `POST /api/TodoItems/Pagination` returns one page plus the total count.
- **Seed data** — startup inserts dummy todo items in batches of 1,000 until the table reaches 10,000, then clears the change tracker.
- **Tooling** — `dotnet-tools.json` pins `dotnet-ef` for migrations.
- **Secrets** — the connection string, JWT key, API key and email password are placeholders; fill in your own values locally.

## Session 29 in a nutshell

`29.API` hardens the auth flow and adds email:

- **Refresh tokens** — `AppUser` stores `RefreshToken` + `RefreshTokenExpiresOn`; `TokenService` creates a 64-byte random token and the `UpdateUserWithRefreshToken` migration adds the columns.
- **Refresh endpoint** — `POST /api/Auth/refresh-token` returns a new access token, rotating the refresh token when it is close to expiry.
- **Cancellation** — `CancellationToken` flows from the controller through the repositories and `CommitAsync`; `ExceptionMiddleware` logs cancelled requests instead of treating them as errors.
- **Email** — `IEmailService` + `EmailService` send HTML mail through MailKit/SMTP using `EmailSettings` from configuration.
- **Secrets** — the email address and app password are placeholders in `appsettings.json`.

## Session 28 in a nutshell

`28.API` adds real authentication to the API:

- **Identity** — `AppDbContext` now extends `IdentityDbContext<AppUser>`; the `Update` migration creates the Identity tables and adds `FullName` to `AppUser`.
- **JWT** — `TokenService` builds a signed token from the user's id, email, name and roles; `JWT:SecritKey` and `JWT:DurationInMininsts` live in `appsettings.json`.
- **Login** — `POST /api/Auth/login` checks the password with `UserManager` and returns the access token.
- **Authorization** — `UseAuthentication()` + `[Authorize]` protect endpoints; Scalar shows the bearer padlock through `BearerSecuritySchemeTransformer`.
- **Seeding** — startup creates the `Admin` and `User` roles and an `admin@demo.com` user.
- **AI tools** — `AisController` v2 uses `Microsoft.Extensions.AI` with function calling over the repositories (read categories, read todo items, mark a task completed).
- **Secrets** — the API key and JWT secret are placeholders; replace `<your api key>` and `<your jwt secret key>` locally and never commit real values.

## Session 27 in a nutshell

`27.API` builds on the layered API and adds three practical patterns:

- **Unit of work** — `IUnitOfWork` exposes `CommitAsync`, `Repository<T>()` and `CustomRepository<TRepo>()`, so one `SaveChanges` call ends a request.
- **Transactions** — `ExecuteInTransactionAsync` wraps the category + todo item creation; any failure rolls both changes back.
- **Mapster** — `MapConfigs` maps `TodoItem` to `TodoItemToReturn` (renaming `Title` to `Name` and flattening `Category` to its name) with `Adapt<T>()`.
- **AI chat** — `AisController` calls a Groq-hosted model through `IHttpClientFactory`; add your own key where the code says `<your api key>`.
- **Secrets** — API keys and the JWT secret are placeholders in the repo; never commit real keys.

## Session 26 in a nutshell

`26.API` turns the single-project API from session 25 into a layered,
database-backed API:

- **`Dome.Core`** — entities (`BaseEntity`, `Category`, `TodoItem`) and repository contracts.
- **`Dome.Infrastructure`** — EF Core `AppDbContext`, `GenericRepository<T>`, `TodoItemRepository` with eager loading (`Include`), and two migrations (`IniailCreate`, then `AddCatigoryAndTodoItemRelationshep`).
- **`Dome.Services`** — reserved for business logic in a later session.
- **`Demo.API`** — controllers, DTOs (`CreateTodoItemDto`, `TodoItemToReturn`), exception middleware, Serilog and Scalar.
- **Database** — SQL Server; `DatabaseMigrator` applies migrations and seeds the three categories on startup.
- **Errors** — one `ApiResponse` shape for validation, 404 and unhandled exceptions (stack trace only in development).
- **Logging** — Serilog writes to the console and to per-level daily files under `Logs/`.
- **API docs** — Scalar UI at `/scalar/v1`; `ReferenceHandler.IgnoreCycles` stops entity navigation loops.

## Suggested study order

```
C# basics ─► OOP ─► advanced C# ─► data access ─► HTML/CSS/JS ─► MVC/API
   01–05      06–07      08–12         13–14         15–16       17–30
```

Do the sessions in order — every web session reuses concepts from the C# ones.
The `- Copy` folders (04, and in other sections) are alternative takes on the same
lesson; use them for revision, not as a separate topic.

## Repo layout

```
Depi-SHR5-SWD5-S1/          ← you are here (sessions 01–30)
├── 01. Csharp1/
├── ...
├── 30.API/
├── .gitignore
├── LICENSE
└── README.md               ← this map
```

Other branches in this repository:

| Branch | Contents |
| ------ | -------- |
| `Depi-SHR5-SWD5-S1` | **this section** — sessions 01–30 |
| `Depi-SHR5-SWD5-S2` | sister section — sessions 01–35 (includes `ApiCall`, `MVC4`–`MVC9`, layered Web API, AI chat, JWT auth with refresh tokens, email, pagination) |
| `Depi-SHR4-SWD5` | graduated group — archived |
| `main` | repo map + shared materials (`materials/`) |

> Shared interactive HTML labs (EF Core tracking, sync/async, middleware,
> architecture, onion API) live on `main` under
> [`materials/`](https://github.com/Ibra-himAbdo/depi-setions/tree/main/materials).
> They apply to both sections.

## License

See [LICENSE](LICENSE).

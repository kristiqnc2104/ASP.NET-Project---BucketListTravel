# BucketListTravel

A travel destination catalog and personal trip-planning web application built with ASP.NET Core 8.0 MVC, Web API, Entity Framework Core, and MS SQL Server.

## Table of Contents

- [Project Concept](#project-concept)
- [Technologies Used](#technologies-used)
- [Features](#features)
- [Architecture and Layers](#architecture-and-layers)
- [Design Decisions](#design-decisions)
- [Services Overview](#services-overview)
- [Database Model and Seeding](#database-model-and-seeding)
- [Validations and Security](#validations-and-security)
- [Setup Instructions](#setup-instructions)
- [Default Accounts and Quick Walkthrough](#default-accounts-and-quick-walkthrough)
- [Testing and Code Coverage](#testing-and-code-coverage)
- [Contact](#contact)

## Project Concept

BucketListTravel lets users browse travel destinations, save places they want to visit into a personal bucket list, track preparation checklists for each trip, and post reviews with ratings.

- **Guests** can browse the paginated catalog, search by keyword, filter by category and country, sort results, use live search suggestions, and read destination reviews.
- **Registered Users (`User` role)** can maintain a private bucket list with visit statuses (`Want to visit`, `Planned`, `Visited`), planned dates, and notes; manage interactive checklists for each saved destination; write, edit, and delete their own reviews; and create, edit, or soft-delete their own catalog destinations.
- **Administrators (`Administrator` role)** have access to a separate `Admin` MVC Area with a statistics dashboard, destination moderation (edit, soft-delete, restore), category management, review moderation, and user role management.

This project expands my initial *ASP.NET Fundamentals* application for the **ASP.NET Advanced** course at SoftUni, adding a multi-project layered architecture, an `Admin` MVC Area, role-based authorization, search/filtering/sorting, pagination, AJAX checklist toggling, a Web API endpoint with Swagger and CORS, custom error pages, and automated NUnit unit and integration tests.

## Technologies Used

| Technology | Version | Purpose |
|---|---|---|
| ASP.NET Core MVC & Web API | 8.0 | Web application, MVC Areas, and JSON API endpoint |
| Entity Framework Core | 8.0.32 | Code-First ORM, migrations, global query filters, seeding |
| MS SQL Server (Express) | - | Relational database |
| ASP.NET Core Identity | 8.0.32 | Cookie authentication and role management (`User`, `Administrator`) |
| Swashbuckle.AspNetCore | 8.1.4 | OpenAPI / Swagger UI documentation in Development |
| Bootstrap & Custom CSS | 5.1.0 | Responsive layout, forms, and custom error pages |
| Vanilla JavaScript (`fetch`) | ES6+ | Client scripts in `wwwroot/js/` for AJAX checklists, live search, and UI actions |
| jQuery Validation | 1.19.5 | Unobtrusive client-side form validation |
| NUnit / Moq / EF Core InMemory | 4.2.2 / 4.20.72 / 8.0.32 | Isolated service unit testing |
| Coverlet (`coverlet.collector`) | 6.0.2 | Code coverage collection for unit tests |
| `Microsoft.AspNetCore.Mvc.Testing` | 8.0.32 | End-to-end HTTP integration tests via `WebApplicationFactory` |

## Features

### Public Catalog and Live Search API
- Paginated destination catalog (6 destinations per page) with page links that preserve active search, filter, and sort query parameters.
- Combined keyword search (name, country, description), category filter, country filter, and 5 sorting options (Name A-Z, Name Z-A, Country A-Z, Highest Rated, Most Reviewed).
- Live search suggestions powered by `GET /api/destinations/suggestions?term=...` (`DestinationsApiController`) and `wwwroot/js/destination-live-search.js` (200ms debounce and `AbortController`).
- Destination details page displaying category, description, average rating, review count, and traveler reviews.

### Personal Bucket List, Checklists, and Reviews (`User` Role)
- Personal bucket list (6 entries per page) with status tracking (`Want to visit`, `Planned`, `Visited`), planned date validation, and notes.
- Per-trip preparation checklists (`ChecklistItem`) with AJAX completion toggling via `fetch()` and a `<noscript>` form submit fallback that redirects back to the checklist page.
- Destination reviews with 1-5 star ratings and comments (limited to one active review per user per destination; authors can edit or delete their own reviews).
- Destination management page (`/Destination/Manage`) where users can add new destinations with live image URL preview, edit entries they created, and bulk soft-delete selected entries.

### Administration Area (`Areas/Admin`, `Administrator` Role)
All 5 Admin controllers inherit from `AdminBaseController` (decorated with `[Area("Admin")]` and `[AdminOnly]`):
- **Dashboard (`DashboardController`):** Overview counts for users, active and deleted destinations, categories, bucket list saves, active and deleted reviews, plus the top 5 most saved destinations.
- **Destination Moderation (`DestinationManagementController`):** View all destinations (including soft-deleted and seeded items), edit any destination with live image preview, soft-delete, and restore (blocking restores that would conflict with an active destination of the same name and country).
- **Category Management (`CategoryManagementController`):** Create, rename, and delete unused categories (deletion is blocked if any destination references the category).
- **Review Moderation (`ReviewManagementController`):** Inspect all reviews, soft-delete inappropriate ones, and restore deleted reviews while preventing duplicate active reviews per author/destination.
- **User and Role Management (`UserManagementController`):** View user statistics and grant or revoke the `Administrator` role (admins cannot revoke their own admin role).

### Custom Error Pages
- Custom views with SVG illustrations for `400 Bad Request`, `403 Access Denied` (`Areas/Identity/Pages/Account/AccessDenied.cshtml`), `404 Not Found`, and `500 Internal Server Error`, plus a fallback `Error.cshtml`.

## Architecture and Layers

The solution is split into 8 projects (6 application projects and 2 test projects):

```text
ASP.NET-Project---BucketListTravel/
├── BucketListTravel.Common/             # Validation/UI/role constants, enums, ISoftDeletableEntity
│   └── Common/
├── BucketListTravel.Data.Models/        # EF Core entities: Category, Destination, BucketListEntry, Review, ChecklistItem
│   └── Models/
├── BucketListTravel.Data/               # DbContext, Fluent API, seeding, migrations, repositories
│   ├── Configurations/                  # CatalogSeedConfiguration, IdentitySeeder
│   ├── Migrations/                      # EF Core Code-First migrations
│   └── Repository/                      # BaseRepository, BaseSoftDeletableRepository, entity repositories
├── BucketListTravel.Services/           # Business logic layer (independent of Web and ViewModels)
│   └── Services/
│       ├── Interfaces/                  # IDestinationService, IBucketListService, IReviewService, IChecklistService, IAdminService
│       ├── DTOs/                        # Data Transfer Objects
│       └── *Service.cs                  # Service implementations
├── BucketListTravel.ViewModels/         # Presentation ViewModels with validation attributes
│   └── ViewModels/
├── BucketListTravel/                    # Startup ASP.NET Core MVC & Web API project
│   ├── Areas/Admin/                     # Admin MVC Area (AdminBaseController + 5 controllers + views)
│   ├── Areas/Identity/                  # Identity Razor Pages
│   ├── Attributes/                      # [AdminOnly] authorization attribute
│   ├── Controllers/                     # 5 MVC controllers + Api/DestinationsApiController
│   ├── Extensions/                      # ServiceCollectionExtensions (assembly-scanning DI)
│   ├── Views/                           # Razor layouts, views, partials, error views
│   ├── wwwroot/                         # CSS and externalized JS modules (wwwroot/js/)
│   ├── BucketListTravel.slnx            # Solution file
│   └── Program.cs                       # DI, Identity, CORS, Swagger, middleware pipeline
├── BucketListTravel.Services.Tests/     # NUnit unit tests for all 5 services
└── BucketListTravel.IntegrationTests/   # WebApplicationFactory HTTP integration tests
    └── ControllerTests/
```

### Dependency Direction

```text
BucketListTravel (Web) -> Services -> Data -> Data.Models -> Common
       |                     |         |           |
       +-> ViewModels -------+---------+-----------+-------> Common
```

Controllers communicate with `Services` through DTOs (never referencing `DbContext` or EF entities directly) and map DTOs to `ViewModels` for Razor views. `BucketListTravel.Services` has no dependency on `BucketListTravel.ViewModels` or the Web project.

## Design Decisions

1. **Soft Delete vs. Hard Delete:** Shared public entities (`Destination` and `Review`) implement `ISoftDeletableEntity` with EF Core global query filters (`!IsDeleted`) so moderators can hide and restore records without breaking relationships. Private user records (`BucketListEntry`, cascading to `ChecklistItem`) and unused `Category` rows use hard delete to keep tables clean and let users re-add removed destinations without hitting unique index conflicts.
2. **Filtered Unique Index and Check Constraint on Reviews:** `Reviews` enforces a unique `(AuthorId, DestinationId)` index filtered by `WHERE [IsDeleted] = 0`, plus a SQL check constraint `CK_Reviews_Rating` (`[Rating] >= 1 AND [Rating] <= 5`). If a review is soft-deleted, the author can submit a new one, and `AdminService.RestoreReviewAsync` checks for an active duplicate before restoring.
3. **Progressive Enhancement on Checklists:** `wwwroot/js/checklist-toggle.js` toggles checklist items via `fetch()` with the form's anti-forgery token and updates the completion badge in place. If JavaScript is disabled or the request fails, a `<noscript>` submit button and standard POST redirect return the user to the same checklist page.
4. **Scoped Read-Only CORS Policy:** Instead of enabling CORS globally across cookie-authenticated MVC endpoints, a named policy (`PublicApiCorsPolicy`, configured in `appsettings.json` and restricted to `GET`) is applied only to `DestinationsApiController` via `[EnableCors]`.
5. **Externalized Client Scripts:** All custom JavaScript resides in `wwwroot/js/` (`site.js`, `checklist-toggle.js`, `destination-image-preview.js`, `destination-live-search.js`, `destination-manage.js`) loaded with `asp-append-version="true"`. Confirmation prompts use HTML `data-confirm` attributes and back-navigation buttons use `data-go-back`, leaving zero inline JS handlers in Razor views.
6. **Assembly-Scanning DI Registration:** `ServiceCollectionExtensions` (`RegisterRepositoriesFromAssembly` and `RegisterServicesFromAssembly`) scans the Data and Services assemblies via reflection at startup and registers each repository and `*Service` / `I*Service` pair with scoped lifetimes automatically.

## Services Overview

| Service | Interface | Responsibilities |
|---|---|---|
| `DestinationService` | `IDestinationService` | Catalog search, filtering, sorting, pagination, live search suggestions, category/country lookups (`CategoryOptionDto`), duplicate checks, owner-scoped CRUD, and bulk soft-delete. |
| `BucketListService` | `IBucketListService` | Adding and removing destinations from a user's bucket list, duplicate checks, paginated list retrieval with checklist progress counts, and updating status, planned date, and notes. |
| `ReviewService` | `IReviewService` | Checking review eligibility, creating and editing reviews with rating/comment validation, and soft-deleting reviews as either the author or an administrator. |
| `ChecklistService` | `IChecklistService` | Owner-scoped checklist retrieval (uncompleted tasks first), adding, editing, toggling completion, and hard-deleting tasks. |
| `AdminService` | `IAdminService` | Dashboard statistics and top-5 saved destinations, destination edit/soft-delete/restore (with duplicate checks), category CRUD with assignment guards, review moderation/restore, and toggling the `Administrator` role via `UserManager<IdentityUser>`. |

## Database Model and Seeding

### Entities (5 Custom Entities + ASP.NET Core Identity)

```text
Category (1) ------- (N) Destination (N) ------- (1) IdentityUser [optional Owner]
                              |
              +---------------+---------------+
              v (N)                           v (N)
      BucketListEntry                      Review ---- (1) IdentityUser [Author]
       |           |
       | (1)       +---- (1) IdentityUser [User]
       v (N)
 ChecklistItem
```

- `Category`: Destination category (`Beach & Islands`, `Nature & Wildlife`, `Adventure`, `Culture & History`, `Cities & Food`).
- `Destination`: Catalog entry with `Name`, `Country`, `Description`, `ImageUrl`, `CategoryId`, optional `OwnerId`, and `IsDeleted`.
- `BucketListEntry`: Saved destination per user (`Unique(UserId, DestinationId)`), `Status`, optional `PlannedDate`, `Notes`, and `DateAdded` (UTC).
- `Review`: Traveler review with `Rating` (1-5), `Comment`, `CreatedOn`, `DestinationId`, `AuthorId`, and `IsDeleted`.
- `ChecklistItem`: Trip preparation task (`Title`, `IsCompleted`, `BucketListEntryId`) with cascade delete from `BucketListEntry`.

### Automatic Migration and Seeding
On startup (`Program.cs`):
1. `db.Database.MigrateAsync()` creates or updates the SQL Server database schema automatically (or `EnsureCreatedAsync()` when running on EF Core InMemory during integration tests).
2. `CatalogSeedConfiguration` seeds 5 categories and 10 starter destinations (Santorini, Bora Bora, Banff National Park, Galapagos Islands, Interlaken, Queenstown, Kyoto, Machu Picchu, Barcelona, Istanbul).
3. `IdentitySeeder.SeedRolesAndAdminAsync` creates the `Administrator` and `User` roles, seeds the default administrator (`admin`) and standard demo user (`traveler`) accounts, and assigns the `User` role to any existing account without a role.
4. When `Reviews` and `BucketListEntries` are both completely empty on startup, `IdentitySeeder` also seeds sample demo data for the `traveler` account (3 reviews on Santorini, Kyoto, and Banff National Park; 2 bucket list entries for Santorini and Kyoto with 5 checklist items total) so ratings, checklists, and Admin Dashboard metrics are populated out of the box.

## Validations and Security

### Validation Layers
1. **Client-side:** jQuery Unobtrusive Validation (`_ValidationScriptsPartial`) checks required fields, lengths, ranges, and URLs before form submission.
2. **Controller / ViewModel:** DataAnnotations sharing constants from `EntityValidation` and `ViewModelValidation`, `IValidatableObject` rules (requiring a non-past `PlannedDate` only when `Status == VisitStatus.Planned`), whitespace checks, and `id <= 0` guards returning `400 Bad Request`.
3. **Service layer:** Every service validates IDs, string bounds, ownership, enum values, and business rules independently of controllers.
4. **Database:** Column lengths and nullability, composite unique indexes on `BucketListEntries` and active `Reviews`, and the `CK_Reviews_Rating` check constraint.

### Security Measures
- **SQL Injection:** All database queries use parameterized EF Core LINQ expressions.
- **XSS:** Razor HTML-encodes all view output (no `@Html.Raw`), JS DOM updates use `textContent` and `createElement`, confirmation prompts use `data-confirm` attributes with zero inline JS handlers in Razor views, and `ImageUrl` fields are validated with `[Url]`.
- **CSRF:** All 22 `[HttpPost]` actions (13 public + 9 Admin) are protected with `[ValidateAntiForgeryToken]`, including AJAX requests sent via `FormData`.
- **IDOR and Parameter Tampering:** Entities are never bound to controller actions; the current user ID always comes from server-side claims (`ClaimTypes.NameIdentifier`); ownership is verified in database queries; `RequireUniqueEmail = true` prevents duplicate-email login conflicts; and `DeletePersonalData` detaches owned destinations and deletes user reviews and bucket list entries before deleting an account.
- **Open Redirect:** Authentication flows use `LocalRedirect(returnUrl)`.

## Setup Instructions

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or LocalDB)
- Visual Studio 2022 / JetBrains Rider (or the `dotnet` CLI)

### 1. Clone the repository

```bash
git clone https://github.com/kristiqnc2104/ASP.NET-Project---BucketListTravel.git
cd ASP.NET-Project---BucketListTravel
```

### 2. Restore and build

```bash
dotnet restore BucketListTravel/BucketListTravel.csproj
dotnet build BucketListTravel/BucketListTravel.csproj
```

### 3. Connection string and User Secrets (optional)

By default, [BucketListTravel/appsettings.json](BucketListTravel/appsettings.json) connects to local `.\SQLEXPRESS` with Windows Authentication:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=BucketListTravel;Trusted_Connection=true;Encrypt=False"
}
```

To use a different SQL Server instance or override the seeded admin/demo user credentials via User Secrets, run from the repository root:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\MSSQLLocalDB;Database=BucketListTravel;Trusted_Connection=True;TrustServerCertificate=True" --project BucketListTravel/BucketListTravel.csproj
dotnet user-secrets set "AdminSeed:UserName" "admin" --project BucketListTravel/BucketListTravel.csproj
dotnet user-secrets set "AdminSeed:Email" "admin@bucketlisttravel.com" --project BucketListTravel/BucketListTravel.csproj
dotnet user-secrets set "AdminSeed:Password" "Admin123" --project BucketListTravel/BucketListTravel.csproj
dotnet user-secrets set "UserSeed:UserName" "traveler" --project BucketListTravel/BucketListTravel.csproj
dotnet user-secrets set "UserSeed:Email" "traveler@bucketlisttravel.com" --project BucketListTravel/BucketListTravel.csproj
dotnet user-secrets set "UserSeed:Password" "User123" --project BucketListTravel/BucketListTravel.csproj
```

### 4. Run the application

```bash
dotnet run --project BucketListTravel/BucketListTravel.csproj --launch-profile https
```

- Web app (HTTPS): `https://localhost:7021` (HTTP: `http://localhost:5165`)
- Swagger UI (Development): `https://localhost:7021/swagger`
- Visual Studio 2022 / JetBrains Rider: open `BucketListTravel/BucketListTravel.slnx`, set `BucketListTravel` as the startup project, and run.

Migrations and seeding run automatically on startup. To apply migrations manually from the repository root:

```bash
dotnet ef database update --project BucketListTravel.Data/BucketListTravel.Data.csproj --startup-project BucketListTravel/BucketListTravel.csproj
```

## Default Accounts and Quick Walkthrough

Login at `/Identity/Account/Login` uses **Email + Password**. Unless overridden in User Secrets, two accounts are seeded automatically on first launch:

| Role | Login Email | Display Username | Password |
|---|---|---|---|
| Administrator | `admin@bucketlisttravel.com` | `admin` | `Admin123` |
| User | `traveler@bucketlisttravel.com` | `traveler` | `User123` |

Additional standard accounts can be registered at `/Identity/Account/Register` (passwords require at least 6 characters with an uppercase letter, a lowercase letter, and a digit, e.g. `Travel123`). New registrations receive the `User` role automatically.

### Quick Test Guide for Reviewers
- **Guest (not logged in):** Browse `/Destination` (pagination, category/country filters, sorting), type in the search box to test live suggestions (`GET /api/destinations/suggestions`), and open Santorini or Kyoto to view seeded ratings and reviews.
- **Standard User (`traveler@bucketlisttravel.com` / `User123`):** Open `/BucketList` to inspect the pre-seeded Kyoto and Santorini trips, open a trip checklist to toggle tasks via AJAX without page reload, edit or write a destination review, manage own destinations at `/Destination/Manage`, and visit `/Admin/Dashboard` to verify the custom `403 Access Denied` page.
- **Administrator (`admin@bucketlisttravel.com` / `Admin123`):** Open `/Admin/Dashboard` to see populated statistics and top saved destinations, test editing/soft-deleting/restoring destinations and reviews, manage categories, and toggle the `Administrator` role on other accounts in `/Admin/UserManagement`.
- **Error Handling & API Docs:** Visit `/Destination/Details/9999` (`404`), `/Destination/Details/-1` (`400`), and `/swagger` (in Development) to inspect the custom error pages and OpenAPI definition.

## Testing and Code Coverage

The solution includes 61 automated NUnit tests across two test projects:

### Unit Tests (`BucketListTravel.Services.Tests`)
- 52 NUnit tests using isolated EF Core InMemory databases and Moq, achieving **86.33%** line coverage of `BucketListTravel.Services` (exceeds the 65% requirement):
  - `DestinationServiceTests` (15 tests): CRUD, ownership, soft-delete, filtering, sorting, pagination, live search suggestions.
  - `BucketListServiceTests` (9 tests): adding/removing entries, duplicate prevention, checklist count aggregation, planned date validation.
  - `ReviewServiceTests` (9 tests): eligibility checks, rating/comment validation, editing, and author/admin soft-delete.
  - `ChecklistServiceTests` (7 tests): ordering, adding, editing, toggling completion, and hard-delete.
  - `AdminServiceTests` (12 tests): dashboard statistics, destination/review moderation and restore, category constraints, and role management.

### Integration Tests (`BucketListTravel.IntegrationTests`)
- 9 HTTP integration tests in `DestinationControllerIntegrationTests` using `BucketListTravelWebApplicationFactory<Program>` (`WebApplicationFactory`), verifying paginated catalog pages, search filtering, destination details, custom `404` and `400` responses, login redirects for `/Destination/Manage` and `/Admin/Dashboard`, and `GET /api/destinations/suggestions`.

### Running Tests

Run both test suites from the repository root:

```bash
dotnet test BucketListTravel.Services.Tests/BucketListTravel.Services.Tests.csproj
dotnet test BucketListTravel.IntegrationTests/BucketListTravel.IntegrationTests.csproj
```

Run unit tests with Coverlet code coverage:

```bash
dotnet test BucketListTravel.Services.Tests/BucketListTravel.Services.Tests.csproj --collect:"XPlat Code Coverage"
```

## Contact

Kristiyan - [@kristiqnc2104](https://github.com/kristiqnc2104)

Repository: https://github.com/kristiqnc2104/ASP.NET-Project---BucketListTravel
# 🌍 BucketListTravel

> Discover remarkable destinations, curate your personal travel bucket list, plan trip checklists, share traveler reviews, and manage the catalog through a dedicated administration portal.

![.NET Version](https://img.shields.io/badge/.NET-8.0-512BD4)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core_MVC_%26_Web_API-8.0-0078D4)
![EF Core](https://img.shields.io/badge/EF_Core-8.0-68217A)
![SQL Server](https://img.shields.io/badge/SQL_Server-Express-CC2927)
![NUnit Tests](https://img.shields.io/badge/Tests-61_Passing-2EA44F)
![Service Coverage](https://img.shields.io/badge/Service_Coverage-86.3%25-brightgreen)

---

## 📋 Table of Contents

- [Project Concept](#-project-concept)
- [Technologies Used](#-technologies-used)
- [Features](#-features)
- [Architecture & Layers](#-architecture--layers)
- [Design Decisions](#-design-decisions)
- [Services Overview](#-services-overview)
- [Database Model & Seeding](#-database-model--seeding)
- [Validations & Security](#-validations--security)
- [Getting Started & Setup Instructions](#-getting-started--setup-instructions)
- [Default Accounts & Usage](#-default-accounts--usage)
- [Testing & Code Coverage](#-testing--code-coverage)
- [Contact](#-contact)

---

## 📖 Project Concept

**BucketListTravel** is a multi-layered **ASP.NET Core 8.0 MVC & Web API** web application built for travelers who want to explore world destinations and organize future trips in one place.

- **Visitors** can browse a paginated destination catalog, combine keyword search with category and country filters, sort by name, country, rating, or review popularity, use real-time live search autocomplete, and read community reviews.
- **Registered Users** (`User` role) can build a private travel bucket list with trip statuses (*Want to Visit*, *Planned*, *Visited*), target dates, and personal notes, maintain interactive **AJAX** preparation checklists for each saved trip, publish and manage destination reviews, and contribute new destinations to the catalog.
- **Administrators** (`Administrator` role) have access to a dedicated **`Admin` MVC Area** featuring platform analytics, destination moderation (edit, soft-delete, and restore for both seeded and user-created destinations), category management, review moderation, and user role management.

Developed as an individual project for the **ASP.NET Advanced** course at SoftUni, expanding and re-architecting the initial Fundamentals prototype into a full N-tier solution with automated Unit and Integration test suites.

---

## 🔧 Technologies Used

| Technology | Version | Purpose |
|---|---|---|
| **ASP.NET Core MVC & Web API** | 8.0 | Server-rendered Razor UI, MVC Areas, and RESTful JSON endpoints |
| **Entity Framework Core** | 8.0.32 | Code-First ORM, migrations, global query filters, and seeding |
| **MS SQL Server (Express)** | — | Relational database engine |
| **ASP.NET Core Identity** | 8.0.32 | Authentication, cookie claims, and role-based authorization (`User`, `Administrator`) |
| **Swashbuckle (Swagger UI)** | 8.1.4 | Interactive OpenAPI documentation for Web API endpoints in Development |
| **Bootstrap & Custom CSS** | 5.3 | Responsive layout, cards, admin dashboard, and animated error pages |
| **Vanilla JavaScript (`fetch`)** | ES6+ | Externalized client modules (`wwwroot/js/`) for AJAX checklists and live search |
| **jQuery Validation** | — | Unobtrusive client-side form validation |
| **NUnit, Moq & EF InMemory** | 4.2 / 4.20 | Unit testing of business logic in services + Coverlet code coverage |
| **Mvc.Testing (`WebApplicationFactory`)** | 8.0.32 | End-to-end HTTP integration testing across MVC, Admin, and API routes |

---

## ✨ Features

### 🌐 Public Catalog & Live Search API
- **Paginated Destinations Catalog** (`6` destinations per page) with dynamic pagination controls and route-preserving links.
- **Search, Filtering & Sorting** — combine keyword search (name, country, description), category filter, country filter, and 5 sorting modes (*Name A–Z*, *Name Z–A*, *Country A–Z*, *Highest Rated*, *Most Reviewed*).
- **Live Search Autocomplete (`Web API + Fetch`)** — `GET /api/destinations/suggestions?term=...` returns top matching destinations with ratings in real time (`200ms` debounce and `AbortController` cancellation).
- **Destination Details** — rich overview displaying category, description, average star rating, total review count, and traveler reviews.

### 🧳 Personal Bucket List, Checklists & Reviews (`User` Role)
- **Personal Bucket List** — add/remove destinations, track visit status (*Want to Visit*, *Planned*, *Visited*), set future planned dates, and keep travel notes (`6` entries per page).
- **Interactive Trip Checklists (`AJAX`)** — break down trip preparation into actionable tasks per bucket list entry (`ChecklistItem`), add/edit/delete tasks, and toggle completion asynchronously via `fetch()` without full-page reloads (with progressive form-post fallback).
- **Traveler Reviews** — rate destinations from `1` to `5` stars and write comments (one active review per user per destination; owners can edit or delete their review).
- **User Destination Management** — create new catalog destinations with live image URL preview, edit owned destinations, and bulk soft-delete owned destinations.

### 🛡️ Administration Portal (`Areas/Admin` — `Administrator` Role)
- **Dashboard (`DashboardController`)** — live platform metrics (users, active/deleted destinations, categories, bucket list saves, active/deleted reviews) and a leaderboard of the top 5 most saved destinations.
- **Destination Moderation (`DestinationManagementController`)** — inspect all active and soft-deleted destinations (including seeded catalog items), edit details, soft-delete, and restore removed destinations.
- **Category Management (`CategoryManagementController`)** — create, rename, and delete unused categories (protected against deleting categories that still hold destinations).
- **Review Moderation (`ReviewManagementController`)** — monitor all reviews, soft-delete inappropriate content, and safely restore deleted reviews while preventing duplicate active reviews per author/destination.
- **User & Role Management (`UserManagementController`)** — view user activity statistics and grant or revoke the `Administrator` role (with self-demotion protection).

### 🚨 Custom Error Handling
- Dedicated, styled error views with animated SVG illustrations for **`400 Bad Request`**, **`403 Access Denied`**, **`404 Not Found`**, and **`500 Internal Server Error`** (plus a generic fallback view) wired via `UseStatusCodePagesWithReExecute`, `UseExceptionHandler`, and ASP.NET Core Identity.

---

## 📐 Architecture & Layers

The solution follows a clean **N-tier architecture** split into **8 projects** (6 application assemblies + 2 automated test assemblies) with strict one-way dependencies:

```text
ASP.NET-Project---BucketListTravel/
│
├── BucketListTravel.Common/             # Shared constants, enums, and base entity contracts
│   └── Common/                          # EntityValidation, ViewModelValidation, RoleConstants, UIConstants, Enums, Models
│
├── BucketListTravel.Data.Models/        # Domain entity models
│   └── Models/                          # Category, Destination, BucketListEntry, Review, ChecklistItem
│
├── BucketListTravel.Data/               # DbContext, Fluent API configurations, Seeding, Migrations, Repositories
│   ├── Configurations/                  # CatalogSeedConfiguration & IdentitySeeder
│   ├── Migrations/                      # EF Core Code-First migrations
│   └── Repository/                      # Generic BaseRepository, BaseSoftDeletableRepository & entity repositories
│
├── BucketListTravel.Services/           # Business logic layer (no reference to Web or ViewModels)
│   └── Services/
│       ├── Interfaces/                  # Service contracts (IDestinationService, IBucketListService, etc.)
│       ├── DTOs/                        # Data Transfer Objects (1 class per file)
│       └── *Service.cs                  # DestinationService, BucketListService, ReviewService, ChecklistService, AdminService
│
├── BucketListTravel.ViewModels/         # Presentation ViewModels with DataAnnotations (1 class per file)
│   └── ViewModels/                      # Admin, BucketListEntries, ChecklistItems, Common, Destinations, Reviews
│
├── BucketListTravel/                    # Startup ASP.NET Core MVC & Web API project
│   ├── Areas/Admin/                     # Administration MVC Area (5 controllers + views)
│   ├── Areas/Identity/                  # Identity Login, Register, Logout & Account pages
│   ├── Attributes/                      # Custom [AdminOnly] authorization attribute
│   ├── Controllers/                     # Public/User MVC controllers + Api/DestinationsApiController
│   ├── Extensions/                      # Reflection/DI registration extensions
│   ├── Views/                           # Razor layouts, views, partial views, and custom 400/404/500 error views
│   ├── wwwroot/                         # Static CSS and externalized JS modules (wwwroot/js/)
│   ├── BucketListTravel.slnx            # Visual Studio solution file
│   └── Program.cs                       # DI container, CORS, Swagger, Identity, and middleware pipeline
│
├── BucketListTravel.Services.Tests/     # NUnit unit tests for all 5 services (EF Core InMemory + Moq)
└── BucketListTravel.IntegrationTests/   # End-to-end HTTP integration tests (WebApplicationFactory<Program>)
    └── ControllerTests/                 # DestinationControllerIntegrationTests
```

### Layer Dependency Graph

```text
BucketListTravel (Web) ──► Services ──► Data ──► Data.Models ──► Common
       │                      │          │            │
       └──► ViewModels ───────┴──────────┴────────────┴────────► Common
```

- **Controllers** never access `BucketListTravelDbContext` or repositories directly; they validate HTTP/ViewModel input, delegate business work to `Services` via **DTOs**, and map results to **ViewModels**.
- **`BucketListTravel.Services`** has zero dependency on `BucketListTravel.ViewModels` or `BucketListTravel` (Web).

---

## 🧠 Design Decisions

1. **Hybrid Soft Delete vs. Hard Delete Strategy**
   - **Soft Delete (`ISoftDeletableEntity` + `BaseSoftDeletableRepository`)** is used for shared public entities (**`Destination`** and **`Review`**) combined with EF Core Global Query Filters (`!IsDeleted`). Soft-deleting a destination automatically hides its dependent reviews, bucket list entries, and checklist items from public queries without destroying user data, enabling one-click **Restore** in the Admin Area.
   - **Hard Delete (`DbSet.Remove`)** is used for private user workspace records (**`BucketListEntry`** with cascade delete to **`ChecklistItem`**) and unused **`Category`** records, avoiding database bloat and allowing users to re-add a previously removed destination without unique-index collisions.
2. **Filtered Unique Index & Check Constraints on Reviews**
   - `Reviews` uses a SQL Server filtered unique index `HasIndex(r => new { r.AuthorId, r.DestinationId }).IsUnique().HasFilter("[IsDeleted] = 0")` alongside `CK_Reviews_Rating` (`[Rating] >= 1 AND [Rating] <= 5`). If a review is soft-deleted, the author can write a new review, while `AdminService.RestoreReviewAsync` checks for active duplicates before restoring an older soft-deleted review.
3. **Progressive Enhancement for Asynchronous Features**
   - The AJAX checklist toggle (`checklist-toggle.js`) sends `X-Requested-With: XMLHttpRequest` with the form's anti-forgery token and updates the DOM badge instantly; if JavaScript is unavailable or a network error occurs, the standard `[HttpPost]` form submission handles the update seamlessly.
4. **Scoped Read-Only CORS Policy**
   - Rather than exposing cookie-authenticated MVC endpoints cross-origin, a named CORS policy (`PublicApiCorsPolicy`, configured via `Cors:AllowedOrigins` in `appsettings.json` and limited to `GET`) is applied exclusively to `DestinationsApiController` via `[EnableCors]`.
5. **Externalized Client Scripts & Strict One-Model-Per-File Rule**
   - All client-side JavaScript is organized into dedicated cached modules under `wwwroot/js/` with `asp-append-version="true"` (zero inline `<script>` blocks in Razor views), and every DTO and ViewModel resides in its own dedicated `.cs` file.

---

## ⚡ Services Overview

| Service | Contract | Responsibilities |
|---|---|---|
| **`DestinationService`** | `IDestinationService` | Paginated catalog querying with keyword search, category/country filtering, 5 sorting modes, live search prefix-prioritized suggestions, category/country lookups, duplicate checks, and owner-scoped CRUD + bulk soft-deletion. |
| **`BucketListService`** | `IBucketListService` | Adding/removing destinations to a user's personal bucket list, duplicate protection, paginated retrieval with aggregated checklist completion counters, and status/planned-date/notes updates. |
| **`ReviewService`** | `IReviewService` | Eligibility checks (one active review per user per destination), creating/editing trimmed reviews with rating bounds (`1–5`), and soft-deletion by either the review author or an administrator. |
| **`ChecklistService`** | `IChecklistService` | Owner-verified retrieval (uncompleted items ordered first), creation, editing, AJAX completion toggling, and hard-deletion of trip preparation tasks (`ChecklistItem`). |
| **`AdminService`** | `IAdminService` | Platform dashboard metrics and top-5 destination rankings, global destination moderation (`IgnoreQueryFilters` edit, soft-delete, restore), category CRUD with referential safety checks, review moderation with duplicate-safe restore, and Identity role toggling (`UserManager<IdentityUser>`). |

---

## 💾 Database Model & Seeding

### Domain Entities (5 Custom Entities + ASP.NET Core Identity)

```text
Category (1) ─────────── (N) Destination (N) ─────────── (1) IdentityUser [optional Owner]
                                 │
                 ┌───────────────┴───────────────┐
                 ▼ (N)                           ▼ (N)
         BucketListEntry                      Review ──── (1) IdentityUser [Author]
          │           │
          │ (1)       └──── (1) IdentityUser [User]
          ▼ (N)
    ChecklistItem
```

- **`Category`** — classification for destinations (*Beach & Islands*, *Nature & Wildlife*, *Adventure*, *Culture & History*, *Cities & Food*).
- **`Destination`** (`ISoftDeletableEntity`) — catalog place with `Name`, `Country`, `Description`, `ImageUrl`, `CategoryId`, optional `OwnerId`, and `IsDeleted`.
- **`BucketListEntry`** — user-specific saved destination (`Unique(UserId, DestinationId)`), `VisitStatus` enum, optional `PlannedDate`, `Notes`, and `DateAdded`.
- **`Review`** (`ISoftDeletableEntity`) — `Rating` (`1–5`), `Comment`, `CreatedOn`, `DestinationId`, `AuthorId`, and `IsDeleted`.
- **`ChecklistItem`** — individual trip preparation task (`Title`, `IsCompleted`, `BucketListEntryId`) cascading from `BucketListEntry`.

### Automatic Database Migration & Seeding
On application startup (`Program.cs`):
1. **`db.Database.MigrateAsync()`** creates/updates the SQL Server database schema automatically.
2. **`CatalogSeedConfiguration`** seeds **5 categories** and **10 curated starter destinations** (*Santorini*, *Bora Bora*, *Banff National Park*, *Galápagos Islands*, *Interlaken*, *Queenstown*, *Kyoto*, *Machu Picchu*, *Barcelona*, *Istanbul*).
3. **`IdentitySeeder.SeedRolesAndAdminAsync`** ensures the **`Administrator`** and **`User`** roles exist, seeds the default administrator account (configurable via User Secrets / `appsettings`), and ensures existing users have at least the `User` role.

---

## 🔒 Validations & Security

### Multi-Layer Data Validation
1. **Client-Side Validation:** jQuery Unobtrusive Validation (`_ValidationScriptsPartial`) validates required fields, string lengths, URL formats, and ranges before form submission.
2. **Presentation / Controller Validation:** DataAnnotations on ViewModels (sharing centralized constants from `EntityValidation` and `ViewModelValidation`), `IValidatableObject` custom rules (e.g. `EditBucketListEntryViewModel` requiring a non-past `PlannedDate` when status is `Planned`), whitespace-trimmed length checks, and parameter bounds (`id <= 0` returning `400 Bad Request`).
3. **Service-Layer Defensive Validation:** Every service independently validates null/invalid IDs, string bounds, enum values, ownership, and business invariants so services remain safe even outside MVC controllers.
4. **Database Constraints:** Column `MaxLength`/`Required` rules, unique composite indexes on `BucketListEntries(UserId, DestinationId)` and `Reviews(AuthorId, DestinationId) WHERE [IsDeleted] = 0`, and SQL check constraint `CK_Reviews_Rating`.

### Security Protections
- **SQL Injection Prevention:** 100% parameterized queries through EF Core LINQ (zero raw SQL string concatenation).
- **XSS Prevention:** Automatic Razor HTML encoding across all `.cshtml` views (zero `@Html.Raw`), safe DOM manipulation (`textContent` / `createElement`) in external JS files, and `[Url]` validation on `ImageUrl` fields.
- **CSRF Protection:** Explicit `[ValidateAntiForgeryToken]` on all **19 `[HttpPost]` actions** across public and `Admin` controllers (including AJAX requests via `FormData`).
- **Parameter Tampering, Over-Posting & IDOR Protection:** Entities are never bound to controller actions; current user identity is always read server-side from claims (`ClaimTypes.NameIdentifier`); every edit/delete/checklist operation verifies ownership in the database query; `AdminService` blocks administrators from removing their own `Administrator` role.
- **Open Redirect Protection:** `LocalRedirect(returnUrl)` is enforced on authentication flows.

---

## 🚀 Getting Started & Setup Instructions

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or LocalDB / Developer Edition)
- [Visual Studio 2022 / 2026](https://visualstudio.microsoft.com/) (optional — full CLI workflow is supported)

### 1. Clone the Repository

```bash
git clone https://github.com/kristiqnc2104/ASP.NET-Project---BucketListTravel.git
cd ASP.NET-Project---BucketListTravel
```

### 2. Restore & Build the Project

```bash
dotnet restore BucketListTravel/BucketListTravel.csproj
dotnet build BucketListTravel/BucketListTravel.csproj
```

### 3. Configure Connection String / User Secrets *(Optional)*

Out of the box, [BucketListTravel/appsettings.json](BucketListTravel/appsettings.json) connects to local `.\SQLEXPRESS` using Windows Authentication:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=BucketListTravel;Trusted_Connection=true;Encrypt=False"
}
```

If you use a different SQL Server instance (e.g. `(localdb)\MSSQLLocalDB`) or wish to override the seeded administrator credentials via **User Secrets**, run from the repository root:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\MSSQLLocalDB;Database=BucketListTravel;Trusted_Connection=True;TrustServerCertificate=True" --project BucketListTravel/BucketListTravel.csproj
dotnet user-secrets set "AdminSeed:UserName" "admin" --project BucketListTravel/BucketListTravel.csproj
dotnet user-secrets set "AdminSeed:Email" "admin@bucketlisttravel.com" --project BucketListTravel/BucketListTravel.csproj
dotnet user-secrets set "AdminSeed:Password" "Admin123" --project BucketListTravel/BucketListTravel.csproj
```

### 4. Run the Application

```bash
dotnet run --project BucketListTravel/BucketListTravel.csproj --launch-profile https
```

- **Web App (HTTPS):** `https://localhost:7021` *(HTTP fallback: `http://localhost:5165`)*
- **Swagger UI (Development):** `https://localhost:7021/swagger`
- **Visual Studio:** Open `BucketListTravel/BucketListTravel.slnx`, ensure `BucketListTravel` is the Startup Project, and press **F5**.

*(Migrations and initial seeding run automatically on startup. If you ever want to apply migrations manually from the repository root, run:)*

```bash
dotnet ef database update --project BucketListTravel.Data/BucketListTravel.Data.csproj --startup-project BucketListTravel/BucketListTravel.csproj
```

---

## 👤 Default Accounts & Usage

### Seeded Administrator Account
Unless overridden in User Secrets, the following administrator account is seeded automatically on first launch:

| Role | Email | Username | Password |
|---|---|---|---|
| **Administrator** | `admin@bucketlisttravel.com` | `admin` | `Admin123` |

### Registering a Standard User Account
Navigate to `/Identity/Account/Register` and create an account (passwords require at least 6 characters, an uppercase letter, a lowercase letter, and a digit, e.g. `Travel123`). Newly registered accounts automatically receive the **`User`** role and are signed in immediately.

---

## 🧪 Testing & Code Coverage

The solution includes **61 automated tests** split across two dedicated NUnit test projects:

### 1. Unit Tests (`BucketListTravel.Services.Tests`) — `86.3%` Service Coverage
- **52 NUnit unit tests** following the **Arrange–Act–Assert (AAA)** pattern with isolated `EF Core InMemory` databases and `Moq` mocks (Exceeds the mandatory **65%** service business-logic coverage requirement).
- Covers all 5 business services:
  - `DestinationServiceTests` (15 tests) — CRUD, ownership checks, soft-delete, filtering, sorting, pagination, and live search suggestions.
  - `BucketListServiceTests` (9 tests) — adding/removing entries, duplicate prevention, checklist count projections, and planned-date validation.
  - `ReviewServiceTests` (9 tests) — eligibility checks, rating/comment validation, editing, and author/admin soft-deletion.
  - `ChecklistServiceTests` (7 tests) — task ordering, creation, editing, AJAX completion toggling, and hard-deletion.
  - `AdminServiceTests` (12 tests) — dashboard statistics, destination/review soft-delete & duplicate-safe restore, category constraints, and role management via mocked `UserManager<IdentityUser>`.

### 2. Integration Tests (`BucketListTravel.IntegrationTests`)
- **9 end-to-end HTTP integration tests** powered by `BucketListTravelWebApplicationFactory<Program>` (`WebApplicationFactory`), verifying:
  - Paginated catalog HTML rendering across pages 1 and 2 and search query filtering;
  - Destination details rendering (`200 OK`), custom `404 Not Found` response, and custom `400 Bad Request` response for invalid IDs;
  - Authentication redirects (`302 Redirect` to `/Identity/Account/Login`) for protected user routes (`/Destination/Manage`) and `[AdminOnly]` area routes (`/Admin/Dashboard`);
  - JSON payload and query-length validation on `GET /api/destinations/suggestions`.

### Running the Tests

Run the **Unit Tests** and **Integration Tests** from the repository root (compatible with `.NET 8.0+` CLI):

```bash
dotnet test BucketListTravel.Services.Tests/BucketListTravel.Services.Tests.csproj
dotnet test BucketListTravel.IntegrationTests/BucketListTravel.IntegrationTests.csproj
```

Run Unit Tests with **Coverlet XPlat Code Coverage** collection:

```bash
dotnet test BucketListTravel.Services.Tests/BucketListTravel.Services.Tests.csproj --collect:"XPlat Code Coverage"
```

---

## 📬 Contact

**Kristiyan** – [@kristiqnc2104](https://github.com/kristiqnc2104)

Repository: [https://github.com/kristiqnc2104/ASP.NET-Project---BucketListTravel](https://github.com/kristiqnc2104/ASP.NET-Project---BucketListTravel)

---

*Built as an individual project for the **ASP.NET Advanced** course at SoftUni.*
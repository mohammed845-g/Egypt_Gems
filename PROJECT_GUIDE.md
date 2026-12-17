# Hidden Egypt (Expo_EG) — Project Guide

This guide explains the project as it exists in the repository: its folders and files, how an HTTP request travels through the application, the main feature flows, the database relationships, the system data flow, and the work covered by Phases 0–12. It complements the setup instructions in [README.md](README.md).

## 1. What the project does

Hidden Egypt is a server-rendered ASP.NET Core MVC website for discovering lesser-known Egyptian destinations. Anonymous visitors browse published places. Registered users can save favorites, review places, and suggest new places. Administrators manage published places and categories and moderate suggestions and reviews.

The stack is .NET 11, ASP.NET Core MVC, Razor Views, Bootstrap, custom CSS/JavaScript, Entity Framework Core, SQL Server, and ASP.NET Core Identity. The application is a single MVC project; React is not used.

## 2. How the pieces work together

```mermaid
flowchart LR
    Browser[Browser: Razor HTML + CSS + JavaScript] -->|HTTP request / form| Routing[ASP.NET Core routing]
    Routing --> Auth[Authentication, authorization, antiforgery]
    Auth --> Controller[MVC controller]
    Controller --> VM[ViewModel: input/output shape]
    Controller --> Service[Application service]
    Service --> DbContext[ApplicationDbContext / EF Core]
    DbContext --> SQL[(SQL Server)]
    SQL --> DbContext --> Service --> Controller
    Controller --> View[Razor View]
    View --> Browser
```

Typical request lifecycle:

1. A browser follows a route or submits a form. Query-string values and form fields are model-bound to action parameters or a ViewModel.
2. Routing selects a controller action. Authentication middleware identifies the signed-in user; `[Authorize]` checks roles where required. MVC's global antiforgery filter protects state-changing form posts.
3. The controller performs HTTP-level work: validate `ModelState`, read the authenticated user's ID/role, call the relevant service, and choose a view or redirect.
4. A service owns the use case and data query/update. It uses `ApplicationDbContext` and asynchronous EF Core calls.
5. EF Core translates LINQ into SQL Server queries/commands. Entity configurations define keys, relationships, indexes, precision, and constraints.
6. Read operations project database entities into ViewModels. The controller passes the result to a Razor View.
7. Razor renders HTML. Shared layout, CSS, Bootstrap, local images, and small JavaScript interactions complete the page in the browser.

This separation keeps HTTP concerns in controllers, business workflows in services, persistence in EF Core, and presentation in Razor.

## 3. Repository and folder structure

```text
Egypt_Gems.slnx                  Solution file
README.md                        Setup, run, database, and demo instructions
PROJECT_GUIDE.md                 This architecture and learning guide
.gitignore                       Excludes generated files, local secrets, and local DBs
Egypt_Gems/
├── Controllers/                 Route and HTTP coordination
├── Data/                        EF Core context, configuration, and seed data
├── Migrations/                  Versioned SQL Server schema changes
├── Models/                      Persisted entities and small domain types
├── Services/                    Use cases and reusable database operations
├── ViewModels/                  Input validation and page-specific output data
├── Views/                       Razor templates selected by controllers
├── wwwroot/                     Public static assets (CSS, images, libraries)
├── Properties/                  Local launch profiles
├── Program.cs                   App composition, middleware, routes, startup seeders
├── appsettings*.json            Non-secret application configuration
└── Egypt_Gems.csproj            Target framework and package references
```

### 3.1 Controllers

- `AccountController.cs` — registration, login, logout, role selection, invitation-code check, and access-denied page. Identity's `UserManager` and `SignInManager` are used here.
- `HomeController.cs` — home, About, Privacy, and error page actions; the home page requests featured place data from `PublicPlaceService`.
- `PlacesController.cs` — public Explore list and place details. It validates the requested price range and coordinates review/favorite state for signed-in users.
- `FavoritesController.cs` — authenticated user's favorite list and add/remove actions.
- `ReviewsController.cs` — authenticated review create/update/delete endpoints; ownership is derived from the signed-in principal.
- `SuggestionsController.cs` — authenticated suggestion creation and the current user's suggestion list.
- `Controllers/Admin/DashboardController.cs` — Admin-only dashboard endpoint.
- `Controllers/Admin/AdminPlacesController.cs` — Admin-only place listing, details, create/edit, and activation state.
- `Controllers/Admin/AdminCategoriesController.cs` — Admin-only category maintenance and governorate reference listing.
- `Controllers/Admin/AdminSuggestionsController.cs` — Admin-only suggestion queue, details, approval, and rejection.
- `Controllers/Admin/AdminReviewsController.cs` — Admin-only review moderation.

Controllers do not render SQL or contain the central workflow logic; they call services and return views/redirects.

### 3.2 Data

- `ApplicationDbContext.cs` — EF Core database context. It exposes sets for categories, governorates, places, reviews, favorites, and suggestions; it discovers entity configurations from the assembly.
- `Configurations/CategoryConfiguration.cs` — category constraints and seeded categories.
- `Configurations/GovernorateConfiguration.cs` — governorate constraints and seeded Egyptian governorates.
- `Configurations/PlaceConfiguration.cs` — place field constraints, price precision, and relationships/check constraint.
- `Configurations/ReviewConfiguration.cs` — rating bounds, relationships, and one-review-per-user/place uniqueness.
- `Configurations/FavoriteConfiguration.cs` — relationships and one-favorite-per-user/place uniqueness.
- `Configurations/PlaceSuggestionConfiguration.cs` — suggestion constraints, relationships, and nullable price precision.
- `Seed/ReferenceData.cs` — fixed category/governorate seed values used by EF configuration.
- `Seed/IdentitySeeder.cs` — creates Identity roles and optionally creates the configured Admin from secret configuration. It does not promote an existing visitor account.
- `Seed/DemoDataSeeder.cs` — Development-only sample places and local images; it avoids duplicate sample names and preserves Admin-edited values.

### 3.3 Migrations

- `20261216055215_InitialCreate.cs` — first database schema migration.
- `20261216185715_AddDomainModel.cs` — domain tables, relationships, constraints, and seed data migration.
- `*.Designer.cs` — EF-generated metadata for the corresponding migration; normally changed only by EF tooling.
- `ApplicationDbContextModelSnapshot.cs` — EF's latest model snapshot, used to calculate future migrations.

Migrations are applied by `dotnet ef database update`; startup does not automatically migrate the database.

### 3.4 Models

- `ApplicationUser.cs` — Identity user plus the required display name and creation timestamp.
- `Category.cs` — place classification such as Natural, Historical, Religious, or Entertainment.
- `Governorate.cs` — Egyptian governorate reference record.
- `Place.cs` — published destination, its descriptive/location fields, optional price and hours, image, activation state, and relationships.
- `Review.cs` — a user's rating/comment for one place, with creation/update metadata.
- `Favorite.cs` — relationship recording a user's saved place.
- `PlaceSuggestion.cs` — submitted place candidate, submitter, status, Admin review metadata, and optional notes.
- `Roles.cs` — central constants for the `Admin` and `User` Identity roles.
- `SuggestionStatus.cs` — Pending, Approved, and Rejected workflow states.
- `ErrorViewModel.cs` — request identifier passed to the generic error page.

### 3.5 Services

- `PublicPlaceService.cs` — active public place search/filter/pagination, featured places, details projections, and ratings aggregation.
- `PlaceService.cs` — Admin place create/edit/deactivate workflows and associated image handling.
- `CategoryService.cs` — category list/create/update/delete behavior and reference lists.
- `FavoriteService.cs` — favorite list, add/remove, duplicate handling, and membership checks.
- `ReviewService.cs` — review list and create/update/delete ownership rules, plus Admin moderation operations.
- `PlaceSuggestionService.cs` — user submission/listing and Admin decision workflow; approval creates the public place and records review metadata.
- `AdminDashboardService.cs` — dashboard counts and recent activity projections.

Services receive the DbContext through dependency injection. Read-only EF queries generally use `AsNoTracking()` and project only data needed by the page.

### 3.6 ViewModels

ViewModels are page/form contracts, not database tables.

- `Account/RegisterViewModel.cs`, `Account/LoginViewModel.cs` — account fields and input validation, including selected account type.
- `Places/ExplorePlacesViewModel.cs` — query filters, page state, result count, and cards for Explore Places.
- `Places/PlaceCardViewModel.cs` — compact destination data for cards.
- `Places/PlaceDetailsViewModel.cs` — details page data and review interaction state.
- `Places/PlaceImageCredits.cs` — image attribution metadata for bundled image files.
- `Reviews/ReviewFormViewModel.cs`, `Reviews/ReviewEntryViewModel.cs` — review input and display rows.
- `Favorites/FavoritePlaceViewModel.cs` — favorite listing data.
- `Suggestions/PlaceSuggestionFormViewModel.cs` — new suggestion input and validation.
- `Suggestions/PlaceSuggestionListItemViewModel.cs` — status/list presentation for the submitter.
- `Suggestions/PlaceSuggestionDetailsViewModel.cs` — Admin's suggestion review page data.
- `Suggestions/SuggestionDecisionViewModel.cs` — approve/reject input such as Admin notes.
- `Admin/PlaceFormViewModel.cs` — Admin place fields, validation, select lists, and image upload input.
- `Admin/CategoryFormViewModel.cs`, `Admin/CategoryListItemViewModel.cs` — category edit/list data.
- `Admin/AdminDashboardViewModel.cs`, `Admin/AdminReviewViewModel.cs` — dashboard and moderation projections.

### 3.7 Views

- `Views/_ViewImports.cshtml` — common namespaces and MVC tag helpers for Razor.
- `Views/_ViewStart.cshtml` — sets the shared layout for pages.
- `Views/Shared/_Layout.cshtml` — site frame: document head, navigation, main area, footer, Bootstrap, and optional per-page CSS/JS sections.
- `Views/Shared/_LoginPartial.cshtml` — sign-in/register links or role-aware account links and logout form.
- `Views/Shared/_AdminNav.cshtml` — reusable Admin navigation.
- `Views/Shared/_ValidationScriptsPartial.cshtml` — client-side unobtrusive validation scripts.
- `Views/Shared/Error.cshtml` — generic error page.
- `Views/Home/Index.cshtml`, `About.cshtml`, `Privacy.cshtml` — home, About, and privacy pages.
- `Views/Account/Register.cshtml`, `Login.cshtml`, `AccessDenied.cshtml` — account flows and denied-access response.
- `Views/Places/Index.cshtml` — Explore filters, results, empty state, and pagination.
- `Views/Places/_PlaceCard.cshtml` — reusable card for one public destination.
- `Views/Places/Details.cshtml` — details, rating/reviews, favorite and review actions.
- `Views/Favorites/Index.cshtml` — saved destination list.
- `Views/Suggestions/Create.cshtml`, `Mine.cshtml` — submit a place suggestion and view its status.
- `Views/Admin/Dashboard.cshtml` — Admin overview.
- `Views/AdminPlaces/Index.cshtml`, `Details.cshtml`, `Form.cshtml` — Admin place management pages.
- `Views/AdminCategories/Index.cshtml`, `Form.cshtml`, `Governorates.cshtml` — category management and governorate reference view.
- `Views/AdminSuggestions/Index.cshtml`, `Details.cshtml` — moderation queue and decision form.
- `Views/AdminReviews/Index.cshtml` — review moderation list.

### 3.8 Static files and configuration

- `wwwroot/css/tokens.css` — shared design tokens such as colors and spacing.
- `wwwroot/css/site.css` — shared typography, controls, buttons, and common styles.
- `wwwroot/css/layout.css` — navigation and page-shell styling.
- `wwwroot/css/home.css` — home/About-specific visual rules.
- `wwwroot/css/places.css` — Explore, place details, cards, reviews, and related styles.
- `wwwroot/images/` — hero, authentication, and category images plus image notes.
- `wwwroot/images/places/` — curated local destination images, credits/license notes, and uploaded images under `uploads/`.
- `wwwroot/lib/` — checked-in Bootstrap, jQuery, and validation browser assets.
- `Properties/launchSettings.json` — local launch URLs and Development profile; not production hosting configuration.
- `appsettings.json` and `appsettings.Development.json` — non-secret defaults/logging. Connection strings and Admin secrets belong in User Secrets/environment configuration.
- `Egypt_Gems.csproj` — `net11.0`, nullable/implicit usings, EF Core/SQL Server/Identity package versions, and User Secrets ID.
- `Program.cs` — registers services and Identity, configures cookies and antiforgery, orders middleware, maps MVC routes/static assets, and runs role/demo seeders.

## 4. Feature flows: which files participate

### 4.1 Browse, search, filter, and open a place

`Views/Shared/_Layout.cshtml` links to Explore → `PlacesController.Index` binds `ExplorePlacesViewModel` from the query string → `PublicPlaceService.ExploreAsync` filters active places by text, governorate, category, and price, counts/paginates, and projects cards → `Views/Places/Index.cshtml` renders filters/results/pagination and `_PlaceCard.cshtml` renders each card. Changing filter controls submits the GET form, keeping the URL shareable. A card opens `PlacesController.Details` → `PublicPlaceService.FindActiveAsync` → `Views/Places/Details.cshtml`.

### 4.2 Registration, login, and role enforcement

The shared nav links to `AccountController` → Register/Login ViewModels validate input → Identity stores the user and role → successful login creates the auth cookie. Admin-only controller classes use role authorization; the Admin link is only a UI affordance, not the security boundary. The server checks roles and ownership on each protected request. Admin registration is conditional on a configured invitation code; visitor registration receives the normal `User` role.

### 4.3 Favorites

Place detail form → `FavoritesController` POST → identity comes from authenticated claims → `FavoriteService` checks/adds/removes the relation → EF persists `Favorite` → redirect/feedback. The database unique key prevents duplicate user/place favorites even if duplicate requests race. `FavoritesController.Index` + service + `Views/Favorites/Index.cshtml` renders saved places.

### 4.4 Reviews

The place details page displays review data and an authenticated review form → `ReviewsController` validates the request and derives user identity from claims → `ReviewService` enforces rating and ownership, then persists or deletes → the details projection recalculates average rating from reviews → Razor renders updated details. A uniqueness constraint enforces one review per user/place. Admin moderation uses `AdminReviewsController` and its service operation.

### 4.5 Place suggestions and Admin decisions

Authenticated user form → `SuggestionsController` + `PlaceSuggestionFormViewModel` → `PlaceSuggestionService` stores a Pending suggestion using the signed-in user ID → My Suggestions page reads only that user's suggestions. Admin queue routes are role-protected. Admin details submit Approve/Reject → `AdminSuggestionsController` gets Admin ID from claims → service records status, reviewer, time, and notes; approval creates a public `Place`. The service owns this workflow so repeated or invalid transitions can be rejected consistently.

### 4.6 Admin place/category/dashboard flows

Admin nav → role-protected controller → dedicated form/list ViewModel → `PlaceService`/`CategoryService`/`AdminDashboardService` → EF Core → Admin Razor views. Place forms carry optional entry price, location/hours, curated image choice, and an uploaded image. Place visibility is controlled by the active flag; public queries only return active records.

## 5. ERD — database relationships

This diagram shows the principal domain tables. ASP.NET Core Identity also contributes its standard user, role, claim, login, token, and user-role tables. `ApplicationUser` extends the Identity user table.

```mermaid
erDiagram
    CATEGORY ||--o{ PLACE : classifies
    GOVERNORATE ||--o{ PLACE : locates
    APPLICATION_USER ||--o{ REVIEW : writes
    PLACE ||--o{ REVIEW : receives
    APPLICATION_USER ||--o{ FAVORITE : saves
    PLACE ||--o{ FAVORITE : is_saved
    APPLICATION_USER ||--o{ PLACE_SUGGESTION : submits
    APPLICATION_USER o|--o{ PLACE_SUGGESTION : reviews_as_admin

    CATEGORY {
      int CategoryId PK
      string Name
      string Description
    }
    GOVERNORATE {
      int GovernorateId PK
      string Name
    }
    PLACE {
      int PlaceId PK
      int CategoryId FK
      int GovernorateId FK
      string Name
      string City
      string Description
      decimal EntryPrice "nullable"
      string ImageUrl "nullable"
      bool IsActive
    }
    APPLICATION_USER {
      string Id PK
      string Email
      string FullName
      datetime CreatedAtUtc
    }
    REVIEW {
      int ReviewId PK
      string UserId FK
      int PlaceId FK
      int Rating "1..5"
      string Comment "nullable"
      datetime CreatedAtUtc
    }
    FAVORITE {
      int FavoriteId PK
      string UserId FK
      int PlaceId FK
      datetime CreatedAtUtc
    }
    PLACE_SUGGESTION {
      int SuggestionId PK
      string SubmitterId FK
      string ReviewedByAdminId FK "nullable"
      string Name
      string Status
      decimal EntryPrice "nullable"
      datetime CreatedAtUtc
      datetime ReviewedAtUtc "nullable"
    }
```

**Relationship notes:** One category/governorate can classify many places; each place has one of each. A user can review or favorite many places; each review/favorite belongs to one user and one place. A unique user/place pair is enforced for both reviews and favorites. A suggestion belongs to its submitter and may record the Admin who processed it; the Admin reference is nullable until review. A suggestion is separate from a public place until approval. A place's average rating is calculated from review rows and is not stored as editable data.

## 6. DFD — data flow diagrams

### 6.1 Context diagram (Level 0)

```mermaid
flowchart LR
    Visitor[Visitor] -->|browse/search/filter| App((Hidden Egypt))
    User[Registered User] -->|login, favorite, review, suggestion| App
    Admin[Administrator] -->|manage places, decide suggestions, moderate reviews| App
    App -->|HTML pages, place details, results| Visitor
    App -->|account pages, saved items, statuses, feedback| User
    App -->|dashboard and moderation screens| Admin
    App <--> DB[(SQL Server + Identity)]
    App --> Assets[Local static images and CSS]
    Assets --> App
```

### 6.2 Request/data flow (Level 1)

```mermaid
flowchart TB
    Actor[Visitor / User / Admin] --> UI[Razor page or form]
    UI -->|GET query or POST form| Web[Routing + model binding]
    Web --> Guard{Authentication, role,
    validation, antiforgery}
    Guard -->|allowed| C[Controller]
    Guard -->|rejected| Error[Validation, login, or access-denied response]
    C --> S[Service / use case]
    S -->|read/write| EF[EF Core + ApplicationDbContext]
    EF <--> SQL[(SQL Server)]
    SQL --> EF --> S --> VM[ViewModel projection]
    VM --> R[Razor rendering]
    R --> Actor
    C -->|redirect or view| R
```

The request guard represents several concrete checks rather than a single component: Identity cookie authentication, `[Authorize]` role checks, MVC validation, service ownership checks, database uniqueness/check constraints, and the global antiforgery filter for POSTs.

## 7. Phase-by-phase project history (0–12)

The blueprint contains Phases 0 through 12 (13 numbered stages). The phase summaries below explain the purpose and the resulting implementation visible in the repository. They are not a claim that every detailed blueprint acceptance test was run; the current README records the final verification limits.

| Phase | Goal | What it contributed / how it works now |
|---|---|---|
| 0 — Repository and environment inspection | Understand the existing workspace, tools, and constraints before changing code. | Established that the deliverable is an existing ASP.NET Core solution; changes were made in place and existing work retained. |
| 1 — Requirements and technical decisions | Freeze product scope, architecture, roles, and rules. | The blueprint defines a tourism discovery directory, visitor/User/Admin roles, MVC + Razor + EF Core + SQL Server, nullable prices, and booking/payment exclusions. This prevents feature creep and guides later phases. |
| 2 — MVC foundation | Establish runnable web app, routing, static files, DI, and shared project settings. | `Egypt_Gems.csproj`, `Program.cs`, launch settings, appsettings, shared layout, and the solution form the application foundation. |
| 3 — Domain and database foundation | Model the domain and persist it with EF Core. | `Models/`, `ApplicationDbContext`, entity configurations, reference data, and migrations define tables, relationships, constraints, and seeded categories/governorates. |
| 4 — Authentication and authorization | Support accounts and role-protected actions. | ASP.NET Core Identity is configured in `Program.cs`; account forms/controller manage registration/login/logout; `IdentitySeeder` provisions roles/optional Admin; Admin controllers enforce role authorization. |
| 5 — Global UI shell and design system | Establish consistent branding and reusable page chrome. | Shared layout/partials, design-token CSS, responsive global styles, Bootstrap assets, and home/about visuals form the user interface shell. |
| 6 — Reference data and Admin place management | Allow Admins to manage categories and published destinations. | Admin controllers/views/ViewModels call `CategoryService` and `PlaceService`; places can be created/edited/deactivated with validation, location and image handling. Governorates are seeded reference data and are listed rather than freely edited. |
| 7 — Public discovery | Let anyone explore, search, filter, paginate, and inspect destinations. | `PlacesController`, `PublicPlaceService`, Explore ViewModels, Razor cards/details, query-string filters, pagination, and home featured places implement the public directory. Public reads include active places only. |
| 8 — Reviews and favorites | Let signed-in users save places and provide feedback. | `FavoritesController`/`FavoriteService` and `ReviewsController`/`ReviewService` handle authenticated workflows; ownership and uniqueness rules protect records; place pages calculate average ratings from reviews. |
| 9 — Suggestions and approval workflow | Collect community destination suggestions and publish them after Admin review. | Suggestion controller/service/ViewModels/views handle submitter-owned lists and the Admin queue. Approval produces a public place and stores decision metadata; rejection remains a private workflow result for submitter/Admin. |
| 10 — Admin dashboard and moderation | Give administrators a compact overview and moderation tools. | Dashboard service/ViewModel/view show aggregate and recent data; Admin review and suggestion screens provide moderation actions alongside place/category management. |
| 11 — Quality, security, and responsive polish | Review completed work for buildability, common security rules, usability, and responsive design. | Authorization, input validation, antiforgery filter, ownership checks, database uniqueness, empty states, responsive Bootstrap/CSS, and build verification are part of the delivered app. A dedicated automated test project is not present, and exhaustive end-to-end testing is not claimed. |
| 12 — Documentation and final delivery | Make the repository understandable and reproducible for another developer/demo. | `README.md` documents prerequisites, secrets, database/migrations, run/build, roles, demo flow, structure, and limitations. `.gitignore` excludes local DB/secrets patterns; final build succeeded. Deployment was not performed. |

### Phase workflow in one sentence each

1. **Requirements** decide what the app should be and what is out of scope.
2. **Foundation** makes the project start and route requests.
3. **Domain/data** gives the app tables and relationships.
4. **Identity** identifies users and protects Admin operations.
5. **UI shell** makes pages share layout and visual rules.
6. **Admin CRUD** gives trusted staff a way to maintain the directory.
7. **Discovery** exposes useful published places to everyone.
8. **Engagement** lets accounts save and review places.
9. **Community input** adds suggestion and approval workflows.
10. **Moderation** provides oversight and summary screens.
11. **Quality pass** checks security/usability/build and fixes scoped defects.
12. **Delivery** explains how to configure, run, demonstrate, and review the project.

## 8. Important design and security rules

- `UserId`, Admin identity, and role are obtained from the authenticated server principal, never trusted from submitted form fields.
- Admin authorization is checked on the server; hiding an Admin link is not sufficient protection.
- Price is optional. A missing price means unknown/variable, not necessarily free.
- Reviews and favorites have unique user/place pairs; review ratings are limited to 1–5.
- Only active published places appear in public queries.
- Suggestions remain separate from published `Place` data until an Admin approves them.
- Secrets and SQL credentials belong in User Secrets/environment settings, not tracked JSON or source code.
- Bundled image credits/licenses are documented under `wwwroot/images/places/ATTRIBUTIONS.md`.

## 9. Read this guide alongside

- [README.md](README.md) — exact prerequisites, setup commands, database migration, Admin provisioning, and demo walkthrough.
- `Egypt_Gems/Data/Configurations/` and `Egypt_Gems/Migrations/` — authoritative database rules and schema history.
- `Egypt_Gems/Program.cs` — the application's composition and runtime startup path.

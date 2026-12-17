# Hidden Egypt (Expo_EG)

Hidden Egypt is an ASP.NET Core MVC directory for discovering lesser-known places across Egypt. Visitors can explore published destinations; registered users can save places, write reviews, and suggest destinations; administrators manage places and moderate community content.

## Requirements

- Windows with the .NET 11 SDK.
- SQL Server, SQL Server Express, or SQL Server LocalDB.
- Visual Studio 2026 or another editor is optional.
- The EF Core command-line tool is needed only when creating or applying migrations from the terminal.

The application targets `net11.0` and uses ASP.NET Core Identity, Entity Framework Core 11, SQL Server, Razor Views, and Bootstrap 5.

## First-time setup

Run these commands from the repository root in PowerShell:

```powershell
dotnet restore Egypt_Gems\Egypt_Gems.csproj
```

Configure a connection string using .NET User Secrets. User Secrets are stored outside the repository and override JSON configuration for local development.

For SQL Server LocalDB:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=ExpoEgDb;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True" --project Egypt_Gems\Egypt_Gems.csproj
```

For SQL Server Express, use the matching server name, for example `localhost\SQLEXPRESS`, in the same connection string. If your SQL Server requires SQL authentication, keep the username and password in User Secrets or environment variables; never commit them to `appsettings.json`.

## Database initialization

The repository contains EF Core migrations. It does not apply them automatically at startup. Install the matching EF tool if `dotnet ef` is unavailable, then apply the migrations:

```powershell
dotnet tool install --global dotnet-ef --version 11.0.1
dotnet ef database update --project Egypt_Gems\Egypt_Gems.csproj
```

If the tool is already installed, skip the install command. The migration seeds the initial categories and governorates. In Development, the app also adds its bundled sample places when it starts. The development seeder avoids duplicate sample places, fills missing sample images/prices, and preserves values already supplied by an administrator.

## Configure an Admin account securely

There are two supported ways to create an Admin. Choose one.

### Option A: provision an Admin at startup

Set the email and a strong password with User Secrets before starting the app:

```powershell
dotnet user-secrets set "Admin:Email" "admin@example.com" --project Egypt_Gems\Egypt_Gems.csproj
dotnet user-secrets set "Admin:Password" "ReplaceWithYourOwnStrongPassword9" --project Egypt_Gems\Egypt_Gems.csproj
```

At startup, the identity seeder creates the Admin role and the configured account if it does not already exist. Passwords must be at least 8 characters and include uppercase, lowercase, and a digit. If that email already belongs to a non-admin account, the seeder will not promote it; use a new email or configure the account through an existing trusted administrative process.

### Option B: allow Admin registration with an invitation code

To enable the Admin choice on the registration page, configure a private invitation code:

```powershell
dotnet user-secrets set "Admin:RegistrationCode" "ReplaceWithALongPrivateInvitationCode" --project Egypt_Gems\Egypt_Gems.csproj
```

Share this code only with people who should have full administrative access. Registration with the Admin role is disabled when the code is not configured. The code is not the account password; each Admin still creates and uses their own account credentials.

After an Admin is provisioned, sign in at `/Account/Login` and select **Admin** as the account type. The selected type must match the account's actual server-side Identity role. Do not place real passwords or invitation codes in tracked files, screenshots, or source control.

## Run and build

From the repository root:

```powershell
dotnet build Egypt_Gems\Egypt_Gems.csproj
dotnet run --project Egypt_Gems\Egypt_Gems.csproj
```

The included launch profiles use Development and open the site at `https://localhost:7007` or `http://localhost:5134`. Trust the local ASP.NET Core HTTPS development certificate if prompted. To stop the app, press `Ctrl+C` in the terminal.

The application requires a reachable SQL Server database and a configured `ConnectionStrings:DefaultConnection`. Applying migrations is a separate step; starting the app against a new, unmigrated database will fail.

## Roles and features

- **Visitor:** browse active places, search, filter by governorate/category/price, view details and reviews, and register or sign in.
- **User:** visitor features plus favorites, one review per place, place suggestions, and a private list of their own suggestions.
- **Admin:** dashboard, place and category management, governorate reference list, suggestion approval/rejection, and review moderation.

Role checks and ownership rules are enforced on the server. Prices and opening hours can be missing or change over time; visitors should confirm details with the venue before travelling.

## Demo walkthrough

1. **Visitor:** open Explore Places, search for “Dendera”, try a governorate or category filter, clear filters, and open a place detail page. Browse without signing in to demonstrate public access.
2. **User:** register with account type **Visitor**. Open a place, add it to favorites, submit a rating/review, and suggest a new destination. Open **My Suggestions** to show its pending status.
3. **Admin:** sign in with the provisioned Admin credentials and select **Admin**. Open the dashboard, edit a place, review its entry price/image fields, then approve or reject a pending suggestion and remove a review from the moderation page.
4. **Close:** sign out and revisit Explore Places to show that published places remain publicly browsable.

For a predictable demo, apply migrations first, configure the Admin before the first run, and run the app in Development so the sample places are seeded. Do not use demo credentials on a public or production deployment.

## Repository structure

```text
Egypt_Gems.slnx
README.md
Egypt_Gems/
├── Controllers/       MVC endpoints and Admin controllers
├── Data/              DbContext, EF configurations, and seeders
├── Migrations/        SQL Server schema migrations
├── Models/            Persisted entities and role constants
├── Services/          Place, account-related, review, and workflow logic
├── ViewModels/        Form input and page projections
├── Views/             Razor pages for public, account, and Admin flows
├── wwwroot/           CSS, Bootstrap assets, and attributed images
├── Program.cs         Dependency injection, middleware, routing, seeding
└── Egypt_Gems.csproj  .NET 11 project and package references
```

Bundled image credits and licenses are recorded in `Egypt_Gems/wwwroot/images/places/ATTRIBUTIONS.md`.

## Final acceptance checklist

- [x] .NET 11 MVC project and SQL Server EF Core migrations are present.
- [x] Setup, database initialization, and secure Admin provisioning steps are documented above.
- [x] Visitor, User, and Admin demo walkthrough is documented above.
- [x] `.gitignore` excludes local database files and common local secret files.
- [x] Tracked appsettings files contain no connection string or credentials; no local database or secrets file is tracked.
- [x] `dotnet build Egypt_Gems\Egypt_Gems.csproj` succeeds (final build checked for this delivery).
- [ ] Automated tests: no test project is currently included, so automated test execution is not available in this repository.
- [ ] Deployment: not performed as part of this phase.

## Known limitations

- A SQL Server instance must be installed/running and configured by each developer; schema migrations must be applied manually.
- Sample places are seeded only in Development. Production data must be added through the Admin tools or a separate approved import.
- There is no automated test project in the repository. This README does not claim manual end-to-end verification of every role or flow.
- Place entry prices and opening hours are informational and may change; confirm them with the venue or relevant authority before visiting.
- Admin registration by invitation is only available when the site owner configures `Admin:RegistrationCode` securely.
- No deployment has been performed.

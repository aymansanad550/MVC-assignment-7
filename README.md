# GymManagementSystemG02 - MVC Sessions 06-08

Route Academy MVC assignment, Session 06. ASP.NET Core MVC app for a gym. Session 06 adds
**plan seeding**, one **generic repository** for every entity, the **Membership** module
(index, create, cancel), the **Attachment Service** for member photos, and the **Session**
module task (index, details, create, edit, delete with calculated status).

Everything from Sessions 03, 04 and 05 is still here: the Member, Trainer and Plan modules,
AutoMapper profiles and the entity configurations.

| | |
|---|---|
| Framework | ASP.NET Core MVC on .NET 9 (`net9.0`) |
| Database | SQL Server through EF Core 9 (`Microsoft.EntityFrameworkCore.SqlServer`) |
| Solution file | `GymManagementSystemG02.sln` (repository root) |
| Project | `GymManagementSystemG02/GymManagementSystemG02.csproj` |
| Database name | `GymDb02` |

## Requirements

* .NET 9 SDK - https://dotnet.microsoft.com/download/dotnet/9.0
* SQL Server (Express, Developer or Standard) or SQL Server LocalDB, which installs with Visual Studio

## Open, build and run

Open `GymManagementSystemG02.sln` in Visual Studio or Rider and press F5, or from the repository root:

```
dotnet build
dotnet run --project GymManagementSystemG02
```

The console prints the URL the app listens on (http://localhost:5000 by default). The default route is the Plans list.

## What Session 06 adds

### 1. Plan seeding (DataSeeding/GymDataSeeding.cs + wwwroot/Files)

The database starts empty, so the first time the app runs it fills three tables from JSON files in
`wwwroot/Files` and then never seeds them again (each table is only seeded while it is still empty):

| File | Table | Rows |
|---|---|---|
| `wwwroot/Files/plans.json` | Plans | 4 (Basic, Standard, Premium, Annual) - the seed file the session ships |
| `wwwroot/Files/trainers.json` | Trainers | 3 (demo data, so the Session pages work) |
| `wwwroot/Files/members.json` | Members | 4 (demo data, so the Membership pages work) |

`Program.cs` applies the migrations first, then calls
`GymDataSeeding.SeedAsync(dbContext, Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files"), logger)`,
and the log prints one `[Seed] ... inserted` line per table. The seeder reads a file with
`LoadDataFromJsonFile<T>(folderPath, fileName)` and throws `FileNotFoundException` when the file
is missing.

### 2. Generic repository

`IGenericRepository<TEntity>` / `GenericRepository<TEntity>` hold `GetAllAsync`, `GetByIdAsync`,
`AddAsync`, `UpdateAsync`, `DeleteAsync` and `AnyAsync` once. Every repository extends it and only
adds its own queries:

| Repository (Repositories/Classes, interfaces in Repositories/Interfaces) | Adds |
|---|---|
| `PlanRepository` | plans ordered by duration |
| `MemberRepository` | member with memberships, unique email/phone checks |
| `TrainerRepository` | - |
| `MembershipRepository` | memberships with member + plan, current membership of a member |
| `SessionRepository` | sessions with trainer, trainer time clash check |

### 3. Membership module (`/Membership`)

* **Index** - every membership with the member name, the plan name and the period, plus a status
  badge (Active / Upcoming / Expired) and a Cancel button.
* **Create** - member dropdown (only members without a current membership), plan dropdown built
  with `SelectList`. The end date is calculated on the server: `StartDate.AddDays(plan.DurationDays)`,
  never typed by the user. A start date in the past is refused, and a new membership for a member
  who still has one starts when the current one ends.
* **Cancel** - ends the membership now. A membership that already started keeps its row as
  history (its end date is set to now); one that never started is removed.

### 4. Attachment Service (`/Member`)

`IAttachmentService` is the one place that touches files: `UploadAsync`, `DeleteAsync`, `GetFileAsync`.

* The bytes are saved to `GymManagementSystemG02/Files/members` (outside `wwwroot`), and the
  `Members.Photo` column keeps **only the new file name**.
* Checks before saving: the stream is not empty, the file is at most 5 MB, and the extension is
  `.jpg`, `.jpeg` or `.png`. The name is a new GUID, so two members can both upload `photo.png`.
* `GET /Member/Picture?name=<file>` streams the photo back with the right content type; the member
  list and details page use it, and fall back to `wwwroot/images/default-avatar.png`.
* The old file is deleted when a member's photo is replaced, and the photo file is deleted when
  the member is deleted. If the database save fails, the file that was just written is removed.
* `Path.GetFileName` is applied to every incoming name, so `../../appsettings.json` can't escape
  the folder.

The member forms are `enctype="multipart/form-data"`, and the photo field is optional.

### 5. Session module task (`/Session`)

| Action | What it does |
|---|---|
| Index | description, trainer name, dates, capacity and a calculated status badge |
| Details | all session data plus the trainer name |
| Create | trainer dropdown (`SelectList`) and the validation rules below |
| Edit | only a session that has not started yet can be edited |
| Delete | only a session that is not ongoing can be deleted |

Rules: the start date must be in the future, the end date after the start date, the capacity
between 1 and 25, the trainer must exist, and a trainer can't be double-booked. The status is
calculated from the dates (`Upcoming` / `Ongoing` / `Completed`) and is never stored in the
database.

### 6. Anti-forgery on every POST

`Program.cs` registers `options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute())`, so every
POST is anti-forgery checked by default, on top of the `[ValidateAntiForgeryToken]` attributes on
the actions that change data.

## Set the connection string

Edit `GymManagementSystemG02/appsettings.json`, key `ConnectionStrings:DefaultConnection`.

Shipped value (default local SQL Server instance, Windows authentication):

```
Server=.;Database=GymDb02;Trusted_Connection=True;TrustServerCertificate=True
```

LocalDB instead of a full instance:

```
Server=(localdb)\MSSQLLocalDB;Database=GymDb02;Trusted_Connection=True;TrustServerCertificate=True
```

SQL Server login instead of Windows authentication:

```
Server=localhost;Database=GymDb02;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True
```

You can also override it without editing the file: `set ConnectionStrings__DefaultConnection=...`
on Windows, `export ConnectionStrings__DefaultConnection=...` on macOS/Linux.

You do not have to edit this at all if your machine only has LocalDB: the app falls back to it
automatically and prints which connection it used.

## Create the database

Pick one of these:

1. **Automatic.** Just run the app. On startup `Program.cs` tries the connection string from
   `appsettings.json` first and, if that one fails, SQL Server LocalDB
   (`Server=(localdb)\MSSQLLocalDB`, which installs with Visual Studio). With the connection that
   worked it applies the EF Core migrations, so the `GymDb02` database and every table are created
   if they are missing, it prints which connection it used, for example
   `[Startup] Database ready using the SQL Server LocalDB fallback (Server=(localdb)\MSSQLLocalDB;Database=GymDb02).`,
   and then seeds the plans, trainers and members. If both connections fail it prints the reason
   for each one and the app still starts.
2. **EF Core CLI.** Install the tool once with `dotnet tool install --global dotnet-ef`, then from
   the repository root:
   `dotnet ef database update --project GymManagementSystemG02`
3. **SQL script.** Open `database/GymManagementSystemG02.sql` in SQL Server Management Studio or
   Azure Data Studio and execute it. It creates the database and the full schema, and it is safe
   to run more than once.

The migrations that define the schema are in `GymManagementSystemG02/Migrations`:
`InitialCreate` (Sessions 04-05) and `AddMemberPhoto` (Session 06).

## Project layout

```
GymManagementSystemG02.sln
GymManagementSystemG02/
  Configurations/     EF Core entity configurations (constraints, indexes, column types)
  Contexts/           GymDbContext
  Controllers/        Plan, Member, Trainer, Membership, Session
  DataSeeding/        GymDataSeeding (Session 06 seeding)
  Entities/           Member, Trainer, Plan, Membership, Session, GymUser, Address, enums
  Profiles/           AutoMapper profiles
  Migrations/         InitialCreate, AddMemberPhoto
  Models/             ProductFilter (filters demo)
  Repositories/       Classes/ and Interfaces/: generic repository + one per entity
  Services/           Interfaces + Classes (business rules, AttachmentService)
  ViewModels/         One folder per module
  Views/              Razor views per controller
  wwwroot/            route.css, bootstrap-icons, default-avatar.png, jquery validation, Files/*.json
database/
  GymManagementSystemG02.sql   schema script, safe to re-run
```

Uploaded photos are written to `GymManagementSystemG02/Files/members` at runtime and are ignored
by git.

## Pages

| URL | Page |
|---|---|
| `/Plan` | plans, activate/deactivate, edit |
| `/Member` | members, add with photo, edit, details, delete |
| `/Trainer` | trainers, create, edit, details, delete |
| `/Membership` | memberships, create, cancel |
| `/Session` | sessions, create, details, edit, delete |

## What Session 07 adds

Session 07 is the Analytics and Identity module: the gym gets a dashboard with real numbers, and
only signed-in staff can manage anything.

### 1. Analytics module

- `Services/Classes/AnalyticsService.cs` counts everything in the database with `CountAsync` (members,
  trainers, sessions, plans, memberships, active memberships) and splits the sessions into upcoming,
  ongoing and completed by comparing `StartDate`/`EndDate` with now.
- `Controllers/DashboardController.cs` (`[Authorize]`) greets the signed-in user by name and role.
- `Views/Dashboard/Index.cshtml` shows the KPI cards, the sessions bar with its legend, and the
  coverage ring (active memberships out of all members).

### 2. Identity module

- `Entities/ApplicationUser.cs` adds `FirstName`/`LastName` on top of `IdentityUser`.
- `Contexts/GymDbContext.cs` now inherits `IdentityDbContext<ApplicationUser>`, so the Identity tables
  live in the same database (`GymDb02`). `base.OnModelCreating` is called first, which is what gives
  the Identity entities their keys.
- `Migrations/20261221182651_AddIdentityModule` creates `AspNetUsers`, `AspNetRoles`,
  `AspNetUserRoles`, `AspNetUserClaims`, `AspNetRoleClaims`, `AspNetUserLogins`, `AspNetUserTokens`.
- `Program.cs` registers Identity (`AddIdentity<ApplicationUser, IdentityRole>` with the password rules,
  a 5-attempt / 5-minute lockout and unique email), points it at `GymDbContext`, adds the default token
  providers, sets the cookie paths (`/Account/Login`, `/Account/AccessDenied`) and calls
  `UseAuthentication()` before `UseAuthorization()`.
- `DataSeeding/IdentityDataSeeding.cs` seeds the two roles and the two staff accounts at startup.
- Every management controller is `[Authorize]`: an anonymous visitor is sent to
  `/Account/Login?ReturnUrl=...`, and a signed-in user without the right role goes to
  `/Account/AccessDenied`.

There is no Register page: staff accounts are created by the system.

### 3. Login, Logout, AccessDenied

- `Controllers/AccountController.cs`: Login GET/POST (`PasswordSignInAsync`, honouring `ReturnUrl` and
  the lockout), Logout POST (`SignOutAsync`, POST because a GET link could log the user out from an
  `<img>` on another site), AccessDenied GET.
- Views under `Views/Account/` use `Views/Shared/_AuthLayout.cshtml`.
- The layout shows the signed-in user and a Sign out button.

### 4. Forget Password, Mail Service, Reset Password

- ForgetPassword GET/POST: `GeneratePasswordResetTokenAsync`, `Url.Action(..., Request.Scheme)` builds
  the absolute link, `EmailTemplates.ResetPassword` builds the HTML body, `MailService` sends it.
- The same `CheckYourInbox` page is shown for every email, registered or not, so nobody can test which
  addresses exist.
- `Services/Classes/MailService.cs` uses MailKit: connect to `smtp.gmail.com:587`, `StartTls`,
  authenticate with the Gmail app password, send the `MimeMessage`, disconnect. A mail failure is
  logged, never thrown, so the page still works.
- ResetPassword GET/POST: `ResetPasswordAsync` validates the one-time token and sets the new password.

### Seeded accounts

| Role | User name | Email | Phone | Password |
|---|---|---|---|---|
| SuperAdmin | `GymAdmin` | `Admin@gym.com` | 01000000000 | `Gym@12345` |
| Admin | `FrontDesk` | `desk@gym.com` | 01100000000 | `Desk@12345` |

### Mail settings

`MailSettings:Password` is empty in `appsettings.json` on purpose, so no app password is ever pushed.
Set it locally instead:

```
dotnet user-secrets init
dotnet user-secrets set "MailSettings:Password" "<16-character Gmail app password>"
```

Without it the app still runs: the reset email is logged as a failure and the page flow continues.

### Pages added

| URL | Page |
|---|---|
| `/Account/Login` | sign in |
| `/Account/ForgetPassword` | ask for a reset link |
| `/Account/CheckYourInbox` | same page for every email |
| `/Account/ResetPassword` | choose a new password from the emailed link |
| `/Account/AccessDenied` | signed in, but wrong role |
| `/Dashboard` | KPI cards, sessions bar, coverage ring |

## Session 08 - the demo build

Session 08 is the demo session: the whole system, end to end, in one run. This branch makes that
demo work from a clean clone, and fixes three things that would have broken it in front of an
audience.

### What changed

| Change | Why |
|---|---|
| Login now finds the account by **email** and then signs in by user name | The form asks for an email and validates it as one, but `PasswordSignInAsync` was handed that email while Identity looks users up by `UserName`. Nobody could sign in. |
| Sidebar **Memberships** and **Sessions** are real links | Both pointed at `#`, so the two pages the demo is about were unreachable from the menu. The logo and breadcrumb home icon now go to the dashboard. |
| `database/GymManagementSystemG02.sql` regenerated | The script predated the Identity migration, so anyone who ran it got a database with no `AspNetUsers` table and login failed. It now creates every table of all three migrations. |
| Demo data for **Memberships** and **Sessions** in the seeder | Both pages were empty on a fresh database. Four memberships (one expired, so the Expired filter has something to show) and three sessions (completed, running now, upcoming) are inserted the first time the app runs, next to the existing plan/trainer/member seed files. |

### The demo, click by click

1. Run the app and open the URL it prints. Anonymous visitors are redirected to `/Account/Login`.
2. Sign in as `Admin@gym.com` / `Gym@12345` (SuperAdmin) or `desk@gym.com` / `Desk@12345` (Admin).
3. `/Dashboard` - KPI cards, the sessions bar and the membership coverage ring, all counted in the database.
4. `/Member` - list, search, add a member with a photo, edit contact details, delete.
5. `/Trainer` - list, create, edit, delete.
6. `/Plan` - the seeded plans, edit, toggle active.
7. `/Membership` - four memberships with the All / Active / Upcoming / Expired filters, create a new one, cancel one.
8. `/Session` - completed, ongoing and upcoming sessions; create, edit, delete (an ongoing session refuses to delete).
9. Sign out from the top bar - it is a POST with an anti-forgery token.

### Verified

* `dotnet build` from the repository root: 0 errors.
* The app started and served every page above with HTTP 200 after a real login, with the seeded
  data visible on the Memberships and Sessions pages.
* What was **not** verified here: a real SQL Server. The run above used a temporary SQLite copy of
  the project (same code, different provider) because no SQL Server instance is available in the
  environment the branch was prepared in. The SQL Server path - connection string, migrations,
  and the regenerated `database/GymManagementSystemG02.sql` - is unchanged in the shipped code but
  unexecuted. Run the script or `dotnet run` once on a machine with SQL Server before presenting.

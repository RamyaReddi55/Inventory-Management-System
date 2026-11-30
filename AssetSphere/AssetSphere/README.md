# AssetSphere — Inventory Management System

ASP.NET Core MVC + EF Core (SQLite) implementation of the AssetSphere SRS: asset/inventory
management, RBAC with permission-level authorization, JWT authentication (cookie-delivered),
in-app + email notifications, an audit trail, dashboards, and reports.

> **Build status of this source tree:** this code was hand-written in a sandbox with no .NET SDK
> and no access to NuGet, so it has **not** been compiled or run here. It's a complete, coherent
> implementation of the SRS, but on your first `dotnet build` treat any compiler error as
> something to fix rather than assume the design is wrong — see "Known rough edges" below for
> the spots most likely to need a tweak.

---

## 1. Architecture

```
Browser → Razor Views / Bootstrap 5 / JS → MVC Controllers → Service Layer → EF Core → SQLite
```

- **Controllers** are thin: they validate `ModelState`, call a service, and shape the response.
- **Services** (`Services/Implementations`) hold all business rules (uniqueness checks, BR-xxx
  rules, audit logging, notification fan-out).
- **Data** (`Data/ApplicationDbContext.cs`, `Data/DbSeeder.cs`) is EF Core against SQLite, with
  the connection string in `appsettings.json` so swapping to SQL Server later is a one-line
  change (`UseSqlServer` instead of `UseSqlite`, plus a new connection string).

## 2. Authentication & authorization design

The brief asked for JWT **in addition to** the SRS's own authentication requirement, and to
design a "complementary mechanism" for Razor pages properly rather than bolting on something
insecure. The approach taken:

- A **single** JWT bearer scheme is the source of truth for identity — there's no separate
  cookie-auth scheme running in parallel.
- On login (`AccountController.Login`), the server issues a signed JWT (role + permission claims
  embedded) and writes it into an **HttpOnly, Secure, SameSite=Strict** cookie named
  `access_token`.
- `JwtBearerEvents.OnMessageReceived` (in `Program.cs`) reads the token from that cookie instead
  of an `Authorization: Bearer` header, so normal browser navigation "just works" while the
  underlying mechanism stays JWT end-to-end.
- **Role-based** authorization uses the standard `ClaimTypes.Role` claim (`[Authorize(Roles=...)]`
  / the `AssetManagerOnly` policy).
- **Permission-based** authorization is dynamic: `Authorization/PermissionPolicyProvider.cs`
  resolves any `Authorize(Policy = "Permission:MANAGE_USERS")` policy on demand, and
  `[HasPermission(Permissions.ManageUsers)]` (see `Authorization/HasPermissionAttribute.cs`) is a
  short-hand for that. Permissions are embedded as `permission` claims in the JWT at login time,
  based on the user's role → `RolePermissions` mapping, so they update automatically the next
  time a user logs in after an admin changes their role's permission set.
- A global fallback policy (`RequireAuthenticatedUser`) means **every** action requires a valid
  token unless explicitly marked `[AllowAnonymous]` (only `AccountController`'s login/logout and
  the error pages are anonymous).
- **Logout / invalidation:** the cookie is deleted. Because JWTs are stateless, the token itself
  remains cryptographically valid until it expires (`Jwt:AccessTokenMinutes`, default 60) even
  after "logout" — this is a known, documented limitation of pure stateless JWT and is called out
  in code comments in `AccountController.Logout`. For stricter invalidation, add a server-side
  token blacklist or move to refresh tokens; that was judged out of scope for this academic build.

## 3. Password security

`Helpers/PasswordHasher.cs` implements salted PBKDF2 (SHA-256, 100,000 iterations, random 128-bit
salt) rather than pulling in a third-party hashing package — this keeps the dependency list short
while still following current best practice. `IsPolicyCompliant` enforces the SRS password rules
(8+ chars, upper, lower, digit, special character) both on user creation and password change.

## 4. Getting it running locally

**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
cd AssetSphere
dotnet restore
dotnet run
```

The app seeds its own SQLite database (`AssetSphere/App_Data/assetsphere.db`) and demo data on
first run — no manual `dotnet ef database update` needed for the default setup (see "Switching to
migrations" if you want real EF migrations instead of `EnsureCreated`).

Browse to whatever URL `dotnet run` prints (typically `https://localhost:7080` or
`http://localhost:5080`).

### Demo credentials

| Role                | Username / Email      | Password (default, from appsettings.json) |
|---------------------|------------------------|---------------------------------------------|
| Asset Manager       | `admin` / `admin@demo.com`         | `Admin@123` |
| Inventory Executive | `inventory` / `inventory@demo.com` | `Exec@123`  |

Change these in `appsettings.json` under `SeedData` **before first run** if you want different
seeded passwords (they're only used the first time the database is created).

### Configuration you should change before anything beyond local demo use

- `Jwt:Key` — replace with a long random secret (32+ chars). Don't commit a real one; use
  environment variables or `dotnet user-secrets` in anything beyond local demo.
- `Smtp:*` — set `Smtp:Enabled` to `true` and fill in real SMTP credentials to get actual emails;
  left `false` by default so the app runs out-of-the-box without an SMTP server. With it
  disabled, email "sends" are just logged, and in-app notifications still work normally.
- `ConnectionStrings:DefaultConnection` — point at SQL Server (or elsewhere) for anything beyond
  a local demo; see below.

## 5. Switching to migrations / a persistent production database

This tree ships without pre-generated EF Core migrations because the sandbox that produced it
had no SDK/NuGet access to create and verify them. To move to a proper migrations workflow:

```bash
cd AssetSphere
dotnet tool install --global dotnet-ef   # if you don't already have it
dotnet ef migrations add InitialCreate
```

Then in `Data/DbSeeder.cs`, swap:

```csharp
await db.Database.EnsureCreatedAsync();
```

for:

```csharp
await db.Database.MigrateAsync();
```

To move off SQLite entirely, change `Program.cs`'s `options.UseSqlite(connectionString)` to
`options.UseSqlServer(connectionString)` (after adding the
`Microsoft.EntityFrameworkCore.SqlServer` package) and update `ConnectionStrings:DefaultConnection`
accordingly. No controller or service code needs to change — they only depend on
`ApplicationDbContext`.

## 6. Roles & permissions

Two roles ship out of the box (SRS section 5/6):

- **Asset Manager** — every permission (`VIEW_ASSET`, `CREATE_ASSET`, `EDIT_ASSET`,
  `DELETE_ASSET`, `VIEW_REPORT`, `MANAGE_USERS`, `MANAGE_ROLES`, `MANAGE_PERMISSIONS`,
  `MANAGE_ORGANIZATION`, `VIEW_NOTIFICATIONS`).
- **Inventory Executive** — `VIEW_ASSET`, `CREATE_ASSET`, `EDIT_ASSET`, `DELETE_ASSET`,
  `VIEW_REPORT`, `VIEW_NOTIFICATIONS`. No access to Users, Roles, Permissions, Organisation, or
  Categories (enforced both by hiding the sidebar links and by `[HasPermission]` on every
  relevant controller/action, so a direct URL hit is also blocked, not just the nav link).

An Asset Manager can rebalance exactly which permissions each role carries from
**Roles & Permissions** in the sidebar; changes take effect the next time an affected user logs
in (since permissions are baked into the JWT at login).

## 7. Notifications

- **In-app**: every active user gets a `Notification` row whenever an asset is created, updated,
  or deleted (`Services/Implementations/NotificationService.cs`). The bell icon in the top bar
  shows an unread count; the Notification Centre supports mark-as-read / mark-all-read /
  unread-only filtering.
- **Email**: sent via SMTP (`EmailService.cs`) with the exact subjects from the SRS ("New
  Inventory Added" / "Inventory Updated" / "Inventory Deleted"). A failed send is logged via
  `ILogger` and never throws back into the asset transaction that triggered it — the in-app
  notification and the asset write both still succeed even if SMTP is unreachable.

## 8. Reports

All six SRS reports are implemented under `Controllers/ReportsController.cs` /
`Views/Reports/*`: Inventory Register, Asset Status, Category, Location, Department/User, and
Inventory Activity — each with date-range/category/status/location/department filters, and each
showing report title, organisation name, generated date, applied filters, and total record count.
They render as HTML tables (as the SRS explicitly allows for v1); no PDF/Excel export.

## 9. Testing

`AssetSphere.Tests` (xUnit) covers:

- Password hashing round-trip and policy enforcement.
- Login: valid credentials, wrong password, deactivated user, unknown user.
- Asset creation/update: duplicate Asset Code rejection, assignment-to-inactive-user rejection
  (BR-008), successful creation/assignment.

Run with:

```bash
cd AssetSphere.Tests
dotnet test
```

This is a representative slice of the full testing scope in SRS section 30, not full coverage of
every listed scenario (user CRUD, notifications, reports, every validation rule) — the service
layer is structured so those follow the same pattern if you want to extend it (spin up a
`TestDbFactory.Create()` context, construct the service under test with its dependencies, assert
on the tuple result).

## 10. Known rough edges to check on first build

Since this wasn't compiled in the authoring environment, these are the spots most worth a second
look if `dotnet build` complains:

- Package versions pinned in the `.csproj` files (`8.0.8` for EF Core packages, `7.6.2` for
  `System.IdentityModel.Tokens.Jwt`) — bump to whatever's current via `dotnet list package
  --outdated` if NuGet has moved on.
- `<select asp-for="...">` tag helpers in the Assets/Users forms rely on ASP.NET Core's automatic
  "mark the matching `<option>` as selected" behavior rather than explicit `asp-items` —
  double-check pre-selected values render correctly in Edit views for your exact SDK version.
- The organisation logo upload writes to `wwwroot/uploads/logos` — make sure that folder exists
  and is writable (it's created in the repo, but double-check after copying between machines).

## 11. Out of scope (per SRS section 4 / this brief's section 25)

Barcode/RFID/IoT/GPS tracking, procurement/supplier/warehouse management, ERP/SAP/Oracle/Active
Directory integration, predictive/AI-based analytics, mobile app, PDF/Excel export, Kubernetes/HA/
disaster recovery. All intentionally excluded, matching the SRS's own out-of-scope list.

# ERP: Identity & Access module

Identity & Access is the first module of a modular-monolith ERP. It handles who can sign in and what they may do, and every other module will check the same roles and permissions.

- **Backend:** ASP.NET Core Web API, EF Core, PostgreSQL, Clean Architecture with DDD
- **Frontend:** Next.js (App Router), TypeScript, Redux Toolkit with RTK Query, Tailwind CSS
- **Scope:** Phase 1 (MVP) of the *ERP Identity & Access Specification* (v1.1 draft). Phase 2 and 3 items are listed under [Roadmap](#roadmap-and-known-limitations).

## Contents

1. [What it does](#what-it-does)
2. [Repository layout](#repository-layout)
3. [Prerequisites](#prerequisites)
4. [Quick start](#quick-start)
5. [Configuration reference](#configuration-reference)
6. [API overview](#api-overview)
7. [Security model](#security-model)
8. [Roles and permissions](#roles-and-permissions)
9. [Frontend guide](#frontend-guide)
10. [Testing](#testing)
11. [Troubleshooting](#troubleshooting)
12. [Production build and deployment](#production-build-and-deployment)
13. [Design decisions](#design-decisions)
14. [Roadmap and known limitations](#roadmap-and-known-limitations)

---

## What it does

| Area | Features |
|---|---|
| **Accounts** | Invite-only: an administrator invites, and the user sets a password from an emailed link. No self-registration. Resend an invitation (the newer link replaces the older). Deactivate and reactivate. |
| **Sign-in** | Email and password. Short-lived JWT access token, rotating refresh token with reuse detection. Lockout after repeated failures, with admin unlock. Forced password change on first sign-in. |
| **Passwords** | Forgot and reset by emailed one-time link. Change password (ends the other sessions). Policy: 12 to 128 characters, not a common password, not the user's email. |
| **Sessions** | Users see and revoke their own devices. Administrators see and revoke another user's devices. |
| **Roles and permissions** | Permissions are declared in code (`module.resource.action`) and synced at startup. Roles are named sets of permissions. Custom roles can be created. You can only grant permissions you hold yourself. |
| **Audit log** | Append-only record of security events (sign-ins, role changes, credential changes, denied requests). Searchable, with a detail view. |
| **Admin UI** | Users, invite, user detail, roles with a permission editor, permission catalog, audit log, My account, and a module launcher home page. |

---

## Repository layout

```
ErpSystem/
├── src/
│   ├── Host/
│   │   └── Erp.Api/                       ASP.NET Core host: Program.cs, appsettings, Scalar
│   ├── BuildingBlocks/
│   │   ├── Erp.SharedKernel/              base types, Result, Email, IClock, GuidV7
│   │   └── Erp.Messaging/                 domain-event dispatcher, outbox
│   └── Modules/
│       └── Identity/
│           ├── Identity.Domain/           User, Role, Session, RefreshToken, events, rules
│           ├── Identity.Application/      use-case handlers, ports, options, event handlers
│           ├── Identity.Contracts/        what other modules may use (ICurrentActor, IUserDirectory, ...)
│           ├── Identity.Infrastructure/   EF Core, repositories, tokens, SMTP, caches, migrations
│           └── Identity.Api/              controllers, authorization, middleware, rate limiting
└── web/
    └── erp-web/                           the Next.js frontend
```

**Backend references (dependencies point inwards):**

```
Contracts       -> SharedKernel
Domain          -> SharedKernel
Application     -> Domain, Contracts, Messaging
Infrastructure  -> Application
Identity.Api    -> Application, Contracts, Infrastructure
Erp.Api (host)  -> Identity.Api
```

Application never references EF Core or ASP.NET Core.

**Frontend layout** (`web/erp-web/src`):

```
app/            routes (login, forgot-password, reset-password, accept-invitation, change-password,
                and (app)/ for everything behind sign-in)
components/     ui/ (the small UI kit), layout/ (shell, rail, sidebar, mobile nav), auth/, providers/
features/       auth, account, users, roles, permissions, audit, identity (nav)
lib/            api/ (RTK Query endpoints), store/ (auth + toasts), hooks/, config, permissions,
                modules registry, formatting helpers
```

---

## Prerequisites

| Tool | Notes |
|---|---|
| .NET SDK | The version the solution targets (see `TargetFramework` in the project files) |
| PostgreSQL | Running locally. pgAdmin is handy for looking at the data. |
| `dotnet-ef` | `dotnet tool install --global dotnet-ef` |
| Node.js | 20.9 or newer |
| Mailpit | Catches the emails the API sends (invitations, resets). Run `mailpit.exe`, or the `axllent/mailpit` Docker image. |
| OpenSSL | To generate the token signing key |

Default local ports used below:

| Service | Address |
|---|---|
| Frontend | https://localhost:3000 |
| API | https://localhost:7001 (use the https port from your `launchSettings.json`) |
| Mailpit inbox / SMTP | http://localhost:8025 / localhost:1025 |
| PostgreSQL | localhost:5432 |

Trust the .NET development certificate once: `dotnet dev-certs https --trust`.

---

## Quick start

### 1. Backend

**Create the database** `erp` (schema `identity` is created by the migrations).

**Store the secrets** (run in `src/Host/Erp.Api`):

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:IdentityDb" "Host=localhost;Port=5432;Database=erp;Username=postgres;Password=YOUR_PASSWORD"

# The first administrator, created at startup when it doesn't exist yet
dotnet user-secrets set "Identity:Bootstrap:Email" "admin@erp.local"
dotnet user-secrets set "Identity:Bootstrap:DisplayName" "Administrator"
dotnet user-secrets set "Identity:Bootstrap:Password" "choose a long first password"
```

**Generate the token signing key** (it must be an ES256 / P-256 key; the app refuses to start without one):

```bash
openssl ecparam -name prime256v1 -genkey -noout -out jwt-key.pem
```

```powershell
# PowerShell
dotnet user-secrets set "Identity:Jwt:PrivateKeyPem" (Get-Content jwt-key.pem -Raw)
```
```bash
# bash
dotnet user-secrets set "Identity:Jwt:PrivateKeyPem" "$(cat jwt-key.pem)"
```

Delete `jwt-key.pem` afterwards, and never commit it.

**Point the API at the frontend** in `src/Host/Erp.Api/appsettings.Development.json`:

```json
{
  "Cors": { "AllowedOrigins": [ "https://localhost:3000" ] },
  "Identity": {
    "Links": { "FrontendBaseUrl": "https://localhost:3000" },
    "Smtp": { "Host": "localhost", "Port": 1025, "UseSsl": false }
  }
}
```

**Apply the migrations** from the solution folder. The design-time factory reads `ConnectionStrings__IdentityDb`:

```powershell
$env:ConnectionStrings__IdentityDb = "Host=localhost;Port=5432;Database=erp;Username=postgres;Password=YOUR_PASSWORD"
dotnet ef database update `
  --project src/Modules/Identity/Identity.Infrastructure `
  --startup-project src/Modules/Identity/Identity.Infrastructure `
  --context IdentityDbContext
```

(If you removed the design-time factory, use `--startup-project src/Host/Erp.Api` instead. It reads the user secret.)

**Run it:**

```bash
dotnet run --project src/Host/Erp.Api --launch-profile https
```

On first start the API syncs the permission catalog, creates the system roles, and creates the bootstrap administrator. In Development, the Scalar API reference is served by the host (see `Program.cs` for its path, by default `/scalar/v1`).

### 2. Frontend

```bash
cd web/erp-web
npm install
```

Create `.env.local`:

```
NEXT_PUBLIC_API_URL=https://localhost:7001
```

```bash
npm run dev      # https://localhost:3000 (runs with --experimental-https)
```

The page **must** run over https: the refresh cookie is `Secure` and `SameSite=Strict`.

Check `next.config.ts`: **`cacheComponents` must be `false` (or removed).** With it on, Next.js keeps the pages you leave alive in the background, so forms keep stale state.

### 3. First sign-in

1. Open https://localhost:3000 and sign in as `admin@erp.local` with the bootstrap password.
2. You are sent to **Choose a new password**. Change it. This is required once.
3. From **Identity, Users, Invite user** you can invite people. Emails appear in Mailpit at http://localhost:8025.

---

## Configuration reference

### Backend (`Erp.Api`)

Everything has a default. List only what you want to change. Keep secrets in user secrets or environment variables (`Identity__Jwt__PrivateKeyPem`, and so on).

| Key | Default | Purpose |
|---|---|---|
| `ConnectionStrings:IdentityDb` | none (**required**) | PostgreSQL connection |
| `Identity:Jwt:PrivateKeyPem` | none (**required**) | ES256 signing key (PEM) |
| `Identity:Bootstrap:Email / DisplayName / Password` | none | First administrator, created at startup |
| `Identity:Tokens:AccessTokenLifetime` | 15 min | Access token lifetime |
| `Identity:Tokens:RefreshTokenLifetime` | 7 days | Sliding refresh lifetime |
| `Identity:Tokens:RefreshAbsoluteLifetime` | 30 days | Hard cap for a session |
| `Identity:Tokens:RefreshReuseGraceWindow` | 10 s | Window where a repeated refresh is tolerated |
| `Identity:Lockout:MaxFailedAttempts / Duration` | 5 / 15 min | Account lockout |
| `Identity:Password:MinLength / MaxLength` | 12 / 128 | Password policy |
| `Identity:Links:InvitationLifetime` | 72 h | Invitation link validity |
| `Identity:Links:PasswordResetLifetime` | 1 h | Reset link validity |
| `Identity:Links:FrontendBaseUrl` | `https://localhost:5173` | Base of the links in emails. **Set to the frontend address.** |
| `Identity:RateLimits:LoginPerMinutePerIp` | 10 | Per-IP limit on sign-in |
| `Identity:RateLimits:RefreshPerMinutePerIp` | 30 | Per-IP limit on refresh and link checks |
| `Identity:RateLimits:ForgotPasswordPerHourPerAccount` | 3 | Per typed address |
| `Identity:PermissionCache:Ttl` | 5 min | Safety net. Role and assignment changes invalidate sooner. |
| `Identity:Paging:DefaultPageSize / MaxPageSize` | 20 / 100 | List paging |
| `Identity:Smtp:Host / Port / UseSsl / Username / Password / FromAddress / FromName` | localhost / 1025 / false / none / none / no-reply@erp.local / ERP | Outgoing email |
| `Cors:AllowedOrigins` | none | Origins allowed to call the API with credentials. **Set to the frontend address.** |

### Frontend

| Variable | Purpose |
|---|---|
| `NEXT_PUBLIC_API_URL` | Address of the API. **Baked in at build time**, and visible to every visitor. Never put a secret in a `NEXT_PUBLIC_` variable. |

---

## API overview

Base path `/api/v1`. The browser frontend uses the cookie flow. Other clients send the header `X-Token-Transport: body` and receive the refresh token in the response body.

| Group | Endpoint | Permission |
|---|---|---|
| **Auth** (public) | `POST /auth/login` (rate limited) | |
| | `POST /auth/refresh` (cookie or body, rate limited) | |
| | `POST /auth/accept-invitation` | |
| | `POST /auth/forgot-password` (3 per hour per address, always the same answer) | |
| | `POST /auth/reset-password` | |
| | `POST /auth/check-link` (does an emailed link still work? Uses nothing up.) | |
| **Auth** (signed in) | `POST /auth/logout`, `POST /auth/logout-all`, `POST /auth/change-password` | |
| **Me** | `GET /me`, `GET /me/sessions`, `DELETE /me/sessions/{id}` | signed in |
| **Users** | `GET /users`, `GET /users/{id}` | `identity.users.view` |
| | `POST /users`, `POST /users/{id}/resend-invitation` | `identity.users.invite` |
| | `PUT /users/{id}` (carries the `version`) | `identity.users.edit` |
| | `POST /users/{id}/deactivate`, `POST /users/{id}/reactivate` | `identity.users.deactivate` |
| | `POST /users/{id}/unlock` | `identity.users.unlock` |
| | `POST /users/{id}/role-assignments`, `DELETE /users/{id}/role-assignments/{assignmentId}` | `identity.role-assignments.manage` |
| | `GET /users/{id}/sessions`, `DELETE /users/{id}/sessions`, `DELETE /users/{id}/sessions/{sessionId}` | `identity.sessions.revoke` |
| **Roles** | `GET /roles`, `GET /roles/{id}` | `identity.roles.view` |
| | `POST /roles`, `PUT /roles/{id}`, `PUT /roles/{id}/permissions`, `DELETE /roles/{id}` | `identity.roles.manage` |
| **Permissions** | `GET /permissions` (the catalog) | `identity.permissions.view` |
| **Audit** | `GET /audit-logs` (filters: `text`, `actorId`, `subjectId`, `action`, `outcome`, `from`, `to`, paging) | `identity.audit.view` |

**Errors** use one format (RFC 7807 problem details) with a stable `code`, a user-safe `title`, a `traceId`, and `errors` per field for validation failures. Clients branch on `code`, never on the text.

| Status | When | Example codes |
|---|---|---|
| 400 | Bad input, or an invalid link | `validation.failed`, `auth.invalid_link` |
| 401 | Not signed in, or a failed sign-in | `auth.invalid_credentials`, `auth.invalid_refresh_token` |
| 403 | Missing permission, or password change required | `auth.forbidden`, `auth.password_change_required` |
| 404 | Not found | `identity.user_not_found` |
| 409 | Conflict | `identity.concurrency_conflict`, `identity.role_name_taken`, `identity.email_taken` |
| 429 | Rate limited (with `Retry-After`) | `rate_limit.exceeded` |

**Optimistic concurrency.** Edits to users, roles and role permissions send the `version` they were loaded with. If someone else saved in between, the API answers 409 `identity.concurrency_conflict`.

---

## Security model

- **Access token:** JWT signed with ES256, 15 minutes. The frontend keeps it **in memory only** (never in local storage).
- **Refresh token:** random, stored hashed, rotated on every use, in an **HttpOnly, Secure, SameSite=Strict** cookie with path `/api/v1/auth`. Reusing a rotated token after the 10-second grace window is treated as theft and ends the session. A session also has a 30-day cap.
- **Revocation:** sign-out, password change or reset, and deactivation end sessions. The API checks revocation on every request.
- **Lockout:** 5 failed sign-ins lock the account for 15 minutes. An administrator can unlock it.
- **No account enumeration:** sign-in failures give one message. Forgot-password always answers the same, and its rate limit counts the typed address whether or not it exists. `check-link` answers only yes or no.
- **One-time links:** random 256-bit tokens, stored hashed, single use, and a newer link replaces the older ones.
- **Authorization is enforced by the API**, with `[HasPermission("module.resource.action")]` on each action. Permission checks in the frontend only hide what you can't use. They are a courtesy, not a control.
- **No privilege escalation:** you can only grant permissions you hold yourself. The last active Super Admin can't be deactivated or lose the role.
- **Audit:** every security event is recorded, append-only (enforced in the database). Denied requests (403) are audited. Entries never contain passwords or tokens.
- **Rate limits:** per IP on sign-in and refresh, per address on forgot-password.

---

## Roles and permissions

Permission codes follow `module.resource.action` and are declared in code by each module. The catalog is synced at startup and is read-only in the UI.

| Code | Allows |
|---|---|
| `identity.users.view` | See the user list and details |
| `identity.users.invite` | Invite users, resend invitations |
| `identity.users.edit` | Edit a user's display name |
| `identity.users.deactivate` | Deactivate and reactivate users |
| `identity.users.unlock` | Unlock a locked account |
| `identity.role-assignments.manage` | Assign and remove roles on users |
| `identity.roles.view` | See roles |
| `identity.roles.manage` | Create, edit and delete roles and their permissions |
| `identity.permissions.view` | See the permission catalog |
| `identity.sessions.revoke` | See and revoke another user's sessions |
| `identity.audit.view` | Read the audit log |

System roles (created at startup, can't be renamed or deleted): **Super Admin** (always holds every permission), **User Admin** and **Auditor**.

---

## Frontend guide

### Screens

| Route | Screen | Needs |
|---|---|---|
| `/login` | Sign in | |
| `/forgot-password` | Request a reset link | |
| `/reset-password?token=…` | Choose a new password (checks the link on open) | |
| `/accept-invitation?token=…&email=…` | Welcome, set your password (checks the link on open) | |
| `/change-password` | Forced password change | signed in |
| `/` | Home: module launcher | signed in |
| `/account` | Profile, change password, your access, signed-in devices | signed in |
| `/identity/users` | User list with search, filters, paging | `identity.users.view` |
| `/identity/users/new` | Invite a user | `identity.users.invite` |
| `/identity/users/[id]` | User detail: profile, roles, lock, sessions, deactivate | `identity.users.view` |
| `/identity/roles` | Roles and the permission editor | `identity.roles.view` |
| `/identity/permissions` | Permission catalog with "held by roles" | `identity.permissions.view` |
| `/identity/audit-log` | Audit log with a detail panel | `identity.audit.view` |

### How sign-in works in the browser

1. On page load, `AuthBootstrap` calls `POST /auth/refresh`. The browser sends the HttpOnly cookie, and a session is restored silently.
2. Every API call goes through `baseQueryWithReauth`: it adds the access token, and on a 401 it refreshes **once** (all concurrent callers share one refresh request) and repeats the call.
3. If the refresh is refused, the person is signed out. If it only fails because the server is busy, they are not.
4. `403 auth.password_change_required` sends the person to `/change-password`.
5. Signing out clears the whole Redux store, including every cached answer.

### Conventions

- **Permissions:** use the constants in `lib/permissions.ts`, never typed strings. Menus and pages use `usePermissions()` and `RequirePermission`.
- **Modules:** `lib/modules.ts` is the registry behind the rail and the home page. To add a module: set its status to `installed` with a `permissionPrefix`, add a folder under `app/(app)/`, and add its sidebar.
- **Data:** one RTK Query `api` object. Each feature injects its endpoints. Tags decide what refetches. Mutations with a `version` refetch **only on success**, so a conflict keeps what the person typed.
- **Messages:** results of actions use toasts (`useToast()`). Messages about a field stay next to the field.
- **Forms that should start empty** when you come back are wrapped in `FreshOnVisit`.
- **Theme:** all colors and tokens live in `app/globals.css`. Change a hex value there and it changes everywhere.
- **Small screens:** below 768 px the rail becomes a top bar with a menu drawer, and a module's sidebar becomes a row of tabs.

---

## Testing

### Frontend unit and component tests (Vitest)

```bash
npm test            # one run, no services needed
npm run test:watch
```

17 test files: formatting and parsing helpers, error handling, permission grouping, audit wording, the store, the single-flight refresh and the re-authentication logic (against a fake API with MSW), and the main forms and guards.

### End-to-end tests (Playwright)

12 tests in 8 files, against the real API, database and Mailpit: sign-in and reload, forgot and reset password with replaced links, invitations, permission-aware menus, role creation, edit conflicts, session revocation, and the audit log.

One-time setup:

```bash
npx playwright install chromium
```

Start PostgreSQL, Mailpit and the API. **Relax the sign-in limits** for the API while these run (`appsettings.Development.json`):

```json
{ "Identity": { "RateLimits": { "LoginPerMinutePerIp": 1000, "RefreshPerMinutePerIp": 1000 } } }
```

Then, with an administrator that has already changed the first password:

```powershell
$env:E2E_ADMIN_PASSWORD = "the-current-admin-password"
npm run test:e2e
```

| Variable | Default |
|---|---|
| `E2E_ADMIN_PASSWORD` | none (**required**) |
| `E2E_ADMIN_EMAIL` | `admin@erp.local` |
| `E2E_WEB_URL` | `https://localhost:3000` |
| `E2E_API_URL` | `https://localhost:7001` |
| `E2E_MAILPIT_URL` | `http://localhost:8025` |

The tests create their own users with unique addresses. Users can't be deleted, so run them against a **development** database. Open a failed run with `npx playwright show-report`.

### Backend

Automated backend tests (domain rules, handlers, and integration tests on a real PostgreSQL) are not written yet. See the roadmap. The API test scenario (`.http` file with SQL, Mailpit, restart, rate-limit and race checks) covers the behavior by hand.

---

## Troubleshooting

| Symptom | Likely cause |
|---|---|
| "Cannot reach the server" and a CORS error in the console | `Cors:AllowedOrigins` doesn't contain `https://localhost:3000` exactly, or the API wasn't restarted |
| `ERR_CERT_AUTHORITY_INVALID` | Run `dotnet dev-certs https --trust` and restart the browser |
| Sign-in works, but a reload signs you out | The page isn't on https, or the cookie isn't stored or sent |
| An endless spinner on first load | `NEXT_PUBLIC_API_URL` is wrong. Restart `npm run dev` after editing `.env.local`. |
| The API won't start: "Identity:Jwt:PrivateKeyPem is missing" | The signing key secret isn't set (see Quick start) |
| The API rejects the key | It must be P-256 (`prime256v1`) |
| Emails don't arrive | Mailpit isn't running, or `Identity:Smtp` doesn't point at it. Emails are sent after the commit by the outbox processor, so a stopped processor means no mail. |
| Links in emails open the wrong site | `Identity:Links:FrontendBaseUrl` is wrong |
| Forms keep old text when you come back to a page | `cacheComponents: true` in `next.config.ts`. Set it to `false`. |
| 429 on sign-in during tests | Relax `Identity:RateLimits` for the API while the end-to-end tests run |
| An old reset or invitation link is refused | Expected. A newer link replaces the older, and a link works once. |
| "Someone else changed this…" | Expected after a concurrent edit. Click **Reload**. |

---

## Production build and deployment

**Build**

- `npm run build` compiles and type-checks everything (test files included). `npm start` serves it. TLS is done in front of the app, so `--experimental-https` is for development only.
- `NEXT_PUBLIC_API_URL` is fixed at build time. Build with the production API address.
- `next/font` downloads Inter at build time, so the build machine needs internet access (or self-host the font).

**Deployment decisions that matter**

- **Same site.** The refresh cookie is `Secure; SameSite=Strict`. The frontend and the API must share a registrable domain (for example `app.example.com` and `api.example.com`), or sit behind one host. Unrelated domains break the silent refresh.
- **TLS and a reverse proxy.** The proxy terminates TLS. Configure the API to trust its forwarded headers. Otherwise all requests look like they come from the proxy: the per-IP rate limits share one bucket, and the audit log records the proxy's address.
- **Secrets.** The connection string, the signing key and the bootstrap password come from a secret store or environment variables. After the first sign-in, change the bootstrap password or remove the setting.
- **Settings to set:** `Cors:AllowedOrigins`, `Identity:Links:FrontendBaseUrl`, and `Identity:Smtp` for a real mail provider.
- **Database.** Run migrations as a separate release step, not at application start. Ideally use two logins: one that owns the schema and runs migrations, and a runtime one with data rights only. This matters most for the append-only audit table.
- **One API instance for now.** The permission cache, the revocation cache, the forgot-password limiter and the outbox processor are in-process. Several instances need a shared cache (for example Redis), a shared limiter, and row locking in the outbox processor.
- **Headers.** Set a Content-Security-Policy that allows connections to the API origin, plus HSTS and no framing, in the Next.js config or at the proxy.
- **Pipeline.** Build and test the API, then `npm ci`, type-check, `npm test`, `npm run build`, and the Playwright suite against a temporary stack (PostgreSQL and Mailpit as service containers). Deploy only when everything is green.
- **After release.** Smoke-test sign-in, each module and a reset email. Back up the database and test a restore. Alert on token-reuse detections, spikes of locked accounts, and denied requests.

---

## Design decisions

- **Modular monolith, one deployable.** Modules talk through `Identity.Contracts` only (`ICurrentActor`, `IUserDirectory`, integration events).
- **Handler per use case, controllers not minimal APIs.** Sign-in flows return `Result` (they often still need to save). Everywhere else, rule violations throw `DomainException` or `ValidationException`.
- **Emails go through an outbox**, sent after the commit, at least once. A second delivery can happen after a crash, and only the newest link works.
- **Optimistic concurrency uses PostgreSQL's `xmin`**, with no extra column.
- **Audit names are resolved when the log is read** (current user and role names). The audit table keeps ids and the actor's email at the time.
- **The permission editor and the catalog's "held by roles" column** are computed in the browser from the roles and their permissions.
- **"You don't have access to this page" is not audited.** The browser check never calls the API, and the API audits the requests it rejects. This is a deliberate choice.
- **The roles page doesn't show "assigned to N users".** The API doesn't return that count.

---

## Roadmap and known limitations

**Not built (by the spec's phases)**

- Phase 2: MFA, API keys, scoped roles
- Phase 3: SSO, email change, self-registration, field permissions, delegation

**Open items**

- Automated backend tests (domain, handlers, PostgreSQL integration)
- Production hardening: two database logins, forwarded-headers configuration, shared caches for more than one instance
- Optional: a cooldown between password-reset emails for the same account
- Optional: `ProducesResponseType` attributes, so the API reference documents every response
- Optional: keep the list filters in the address, so the Back button restores them

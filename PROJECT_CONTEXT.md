# PROJECT_CONTEXT.md

Living document capturing the current understanding, decisions, and assumptions for the SoundStore project. Update this file whenever decisions or assumptions change.

## Project Overview

- **Name**: SoundStore
- **Type**: E-commerce storefront for audio equipment (headphones, earbuds, speakers, microphones, accessories)
- **Stack**:
  - Backend: ASP.NET Core 8 Web API (`SoundStore.API`), EF Core 8, Identity + JWT auth, SQLite (default dev), FluentValidation, AutoMapper (registered, currently unused)
  - Frontend: Angular 19 standalone components, signals, Bootstrap 5, ngx-toastr (`SoundStore.Client`)
- **Purpose**: Full-stack store with product catalog, cart, wishlist, orders, reviews, and admin dashboard

## Architecture

- **API**: Controllers -> Services -> `ApplicationDbContext` (services use the DbContext directly; a `GenericRepository<>` exists but is unused and is the only repository abstraction)
- **Auth**: ASP.NET Core Identity + JWT bearer access token (60 min) + rotating refresh token (7 days, stored SHA-256 hashed on the `User` row)
- **DB**: SQLite via EF Core. Schema managed with migrations (see Decisions). Seeding runs idempotently on startup (`DbSeeder`).
- **Frontend**: lazy-loaded standalone routes, signals for client state (auth, cart), HTTP interceptors for auth header / 401-refresh / error toasts, dev proxy `/api` -> `http://localhost:5100`
- **DTOs are co-located inside the interface files** (`IOrderService.cs`, `ICartService.cs`, etc.) rather than a dedicated `DTOs/` folder (only `AuthDtos.cs` and `ProductDtos.cs` live in `DTOs/`). Recognized smell, not yet refactored.

## Key Decisions (2026-08-04)

1. **EF Core migrations replace `EnsureCreatedAsync`**. `Program.cs` calls `Database.MigrateAsync()` on startup. Initial migration `InitialCreate` checked in under `Migrations/`. Schema changes must add migrations, never `EnsureCreated`.
2. **No committed JWT secret**. `appsettings.json` has no `Jwt:Key`. Development uses a dev-only key in `appsettings.Development.json`; production must provide `Jwt__Key` env var with >= 32 bytes or the app refuses to start.
3. **Stock integrity via atomic conditional updates**. Order placement/cancellation decrement/increment stock with `ExecuteUpdateAsync` guarded by `WHERE StockQuantity >= qty` inside an explicit transaction. `Product` also has a `Version` optimistic-concurrency token (long, default 1, incremented on tracked updates). Failed orders leave the cart intact.
4. **Pricing is server-driven config**. Free-shipping threshold, shipping fee, tax rate, low-stock threshold live in `appsettings.json` (`Pricing` section) and are exposed publicly via `GET /api/config`. The Angular checkout reads pricing from there (no client-side duplication).
5. **Refresh-token rotation + replay protection**. Each token issuance hashes the refresh token (SHA-256) before storing; a replayed old refresh token is rejected after rotation. Expiry is configurable (`Jwt:RefreshTokenExpirationDays`).
6. **Auth endpoints rate-limited**. Fixed-window limiter (default 10 req/60 s) via `[EnableRateLimiting("auth")]` on `AuthController`, configured under `RateLimit` settings.
7. **Admin order list is paginated**. `GET /api/orders/admin/all?page=&pageSize=` returns `PaginatedResult<OrderDto>`; user order history stays a list.
8. **Product delete is a soft delete** (`IsActive = false`). Hard FK-restricted deletes of referenced products are avoided.
9. **Email is pluggable**. `IEmailService` with `SmtpEmailService` (configured via `Smtp` settings). If SMTP host is blank, forgot-password emails are logged as warnings and not sent (safe no-op). Reset link points to `App:FrontendBaseUrl` (`/reset-password?...` route does not exist in the UI yet).
10. **Security headers + health endpoints**. `SecurityHeadersMiddleware` (nosniff, frame-deny, CSP, referrer-policy); `/health` and `/health/ready` (EF health check). HSTS/HTTPS redirect only outside Development.
11. **SQLite compatibility constraints** observed: EF+SQLite cannot translate `Sum`/`Avg` over `decimal` or `string.Format` in LINQ; dashboard/review queries materialize groups first and cast money sums to `double` in SQL, back to `decimal` in memory.
12. **Frontend auth single source of truth**. Guards use `AuthService` signals (no direct `localStorage` reads). The auth interceptor uses a single-flight refresh to avoid concurrent `/refresh` storms.

## Assumptions

- **SQLite remains the default database** for dev/demo. Migrations are SQLite-specific; switching to SQL Server requires regenerating migrations (`dotnet ef migrations remove` then `migrations add` against SqlServer). Both EF providers are referenced.
- **Admin capabilities are enforced server-side** (role claims). Client-side `isAdmin` is convenience only; the `roles` value in `localStorage` is tamperable but harmless.
- **No payment processor is wired** — `Payment`/`PaymentStatus` models exist but order placement doesn't create payment records or integrate Stripe/etc. Money is captured, not charged.
- **Email sending is best-effort** until SMTP is configured; no queue/retry.
- **Forgot-password UI route (`/reset-password`) is not implemented in the Angular app** — backend + email link are ready.
- **Cart is per-user and DB-backed** (no guest/anonymous cart). Checkout requires an authenticated user with saved addresses.
- **Seed accounts**: `admin@soundstore.com` / `Admin@123` (Admin role), `customer@soundstore.com` / `Customer@123` (Customer role). Seeding is idempotent.
- **Dev port contract**: API listens on `http://localhost:5100` (`launchSettings.json`); Angular dev proxy forwards `/api` to it. `ng serve` runs on 4200.

## How to Run (development)

```bash
# Backend (from SoundStore.API)
dotnet run          # http://localhost:5100, Swagger at /swagger

# Frontend (from SoundStore.Client)
npm install
npm start           # ng serve, http://localhost:4200, /api proxied to :5100
```

First backend startup creates + migrates the SQLite DB and seeds catalog/roles/users.

## Production Configuration Checklist

- [ ] Set `Jwt__Key` env var (>= 32 bytes random) — required, app refuses to start without it in Production
- [ ] Set `ConnectionStrings__DefaultConnection` (prefer SqlServer; regenerate migrations)
- [ ] Configure `Cors__AllowedOrigins` to the real frontend origin(s)
- [ ] Configure `Smtp` host/credentials + `App__FrontendBaseUrl`
- [ ] Run behind HTTPS reverse proxy (HSTS/HTTPS redirect enabled outside Development)

## Known Remaining Debt / Not Done

- No automated tests (backend or frontend) — highest-value next step.
- `GenericRepository<>` is dead code (nothing injects it); services use DbContext directly. Remove or adopt.
- AutoMapper is registered but unused; hand-written projection mapping is duplicated in a few places.
- `localStorage` for tokens (XSS-exposed); httpOnly cookie scheme would be more secure but larger change.
- Wishlist/category/brand services contain some duplicated product-to-DTO mapping.
- `getAllOrders` frontend service method is paginated-capable but no admin orders page consumes it yet (dashboard uses `recentOrders`).

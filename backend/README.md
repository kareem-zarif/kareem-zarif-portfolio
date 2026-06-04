# Kareem Zarif Portfolio Backend

This backend implements Epic 1:

- **Story 1.1** — Portfolio Identity & Positioning.
- **Story 1.2** — App Shell, Routing, and Layout.

Each story is a self-contained module that repeats the same clean-architecture
(ABP-style) layering, so new modules can be added without touching the others.

## Layers

- `KareemPortfolio.Domain`: business rules, aggregates (`PortfolioIdentity`, `AppShell`), validation, error codes.
- `KareemPortfolio.Application.Contracts`: DTOs, permissions, service contracts.
- `KareemPortfolio.Application`: use cases and DTO mapping.
- `KareemPortfolio.Infrastructure`: JSON persistence and JWT-compatible token service.
- `KareemPortfolio.HttpApi`: controllers, authentication, authorization, localization, error middleware.

## Endpoints

### Story 1.1 — Identity

- `GET /api/portfolio/identity?culture=en&theme=dark`
- `GET /api/portfolio/identity?culture=ar&theme=light`
- `PUT /api/portfolio/identity` (protected)

### Story 1.2 — App Shell, Routing & Layout

- `GET /api/portfolio/app-shell?culture=en&theme=dark`
- `GET /api/portfolio/app-shell?culture=ar&theme=light`
- `PUT /api/portfolio/app-shell` (protected)

### Shared

- `POST /api/auth/login`
- `GET /swagger/v1/swagger.json`

The **app-shell** endpoint returns everything the Angular shell needs to build
its layouts and routing:

- **Brand**: localized name, initials, and tagline.
- **Localization**: default/active culture, supported cultures with native names and per-culture direction (English LTR first, Arabic RTL).
- **Theme**: default/active theme and supported themes (dark default, light supported).
- **Navigation**: separate `publicNavigation` (responsive navbar) and `adminNavigation` (protected sidebar) collections, ordered, with `requiresAuth`, `exactMatch` (active-link state), `icon`, and external/new-tab flags.
- **Footer**: links grouped (`navigate`, `social`, `contact`, `resources`) including GitHub, LinkedIn, email, and CV download.
- **Routes**: the full route registry from Story 1.2 (`/`, `/projects`, `/projects/:slug`, `/experience`, `/contact`, `/admin/login`, `/admin/dashboard`, `/admin/projects`, `/admin/skills`, `/admin/experience`, `/admin/messages`) with layout, `requiresAuth`, and `isDynamic` flags.
- **404 content**: localized title, description, and home call-to-action for the unknown-route page.
- **Design profile**: dark/light theme tokens, responsive breakpoints (mobile/tablet/laptop/desktop), subtle motion guidance, and an accessibility profile (RTL/LTR, reduced-motion).

All localized text is resolved for the requested culture, while the raw
English/Arabic values are returned under `translations` for the admin editor.

## Admin Auth

The protected update endpoints require their module's `*.Manage` permission
(`Portfolio.Identity.Manage`, `Portfolio.AppShell.Manage`). Use `/api/auth/login`
with configured admin credentials to get a bearer token.

Set these values with environment variables before deployment:

- `Authentication__SigningKey`
- `Authentication__AdminUserName`
- `Authentication__AdminPassword`

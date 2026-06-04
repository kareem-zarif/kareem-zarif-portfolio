# Kareem Zarif Portfolio Backend

This backend implements Epic 1, Story 1.1: portfolio identity and positioning.

## Layers

- `KareemPortfolio.Domain`: business rules, identity aggregate, validation, error codes.
- `KareemPortfolio.Application.Contracts`: DTOs, permissions, service contracts.
- `KareemPortfolio.Application`: use cases and DTO mapping.
- `KareemPortfolio.Infrastructure`: JSON persistence and JWT-compatible token service.
- `KareemPortfolio.HttpApi`: controllers, authentication, authorization, localization, error middleware.

## Endpoints

- `GET /api/portfolio/identity?culture=en&theme=dark`
- `GET /api/portfolio/identity?culture=ar&theme=light`
- `POST /api/auth/login`
- `PUT /api/portfolio/identity`
- `GET /swagger/v1/swagger.json`

The identity endpoint returns frontend-ready content for English LTR and Arabic RTL, dark/light theme tokens, responsive breakpoints, and subtle animation guidance.

## Admin Auth

The protected update endpoint requires the `Portfolio.Identity.Manage` permission. Use `/api/auth/login` with configured admin credentials to get a bearer token.

Set these values with environment variables before deployment:

- `Authentication__SigningKey`
- `Authentication__AdminUserName`
- `Authentication__AdminPassword`

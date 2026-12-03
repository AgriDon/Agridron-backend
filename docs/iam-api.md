# Identity & Access Management (IAM) — API Documentation

Bounded context responsible for user registration, transactional email verification (Brevo), password hashing (BCrypt), JWT Bearer authentication, and user profile management.

Architecture decision: [`docs/adrs/0004-jwt-bcrypt-and-brevo-for-iam.md`](adrs/0004-jwt-bcrypt-and-brevo-for-iam.md).

## Base URL & Authentication Header

- **Base URL:** `/api/v1`
- **Authorization Header (protected endpoints):**
  ```http
  Authorization: Bearer <jwt_token>
  ```
- **Localization:** Supports `Accept-Language: en` (default) and `Accept-Language: es` via `ErrorMessages.resx` / `ErrorMessages.es.resx` on RFC 7807 `ProblemDetails` responses.

## Password Policy & Roles

- **Password rules:** 8–128 characters, including at least one uppercase letter, one lowercase letter, one digit, and one special character.
- **Supported roles:** `Farmer` (default) and `Operator` (also `Admin` for administrative profile access).
- **Seeded demo account (fresh databases):** `demo@agridron.pe` / `AgriDron2026!` (pre-verified `Farmer`, active when no prior users exist).

## Authentication Endpoints (`/api/v1/authentication`)

### 1. Register User — `POST /api/v1/authentication/sign-up`
- **Auth:** Public (`[AllowAnonymous]`)
- **Request Body:**
  ```json
  {
    "fullName": "Lucia Torres",
    "email": "lucia@agridron.pe",
    "password": "StrongPass1#",
    "phoneNumber": "+51 987654321",
    "role": "Operator"
  }
  ```
- **Responses:**
  - `201 Created` (`UserResource`): Account created (`emailVerified: false`) and verification email queued via Brevo when `Brevo:Enabled=true`.
  - `400 Bad Request`: Validation error (`UserFullNameRequired`, `UserEmailInvalid`, `UserPasswordTooWeak`, `UserRoleInvalid`).
  - `409 Conflict`: `EmailAlreadyExists`.

### 2. Verify Email — `GET /api/v1/authentication/verify-email?token={token}&redirectUrl={optionalUrl}`
- **Auth:** Public (`[AllowAnonymous]`)
- **Responses:**
  - `200 OK` (`EmailVerificationResource`): Email verified, token consumed/cleared.
  - `302 Found`: Redirects to `redirectUrl` when a valid HTTP/HTTPS URL is provided.
  - `400 Bad Request`: `InvalidVerificationToken`.

### 3. Sign In — `POST /api/v1/authentication/sign-in`
- **Auth:** Public (`[AllowAnonymous]`)
- **Request Body:**
  ```json
  {
    "email": "lucia@agridron.pe",
    "password": "StrongPass1#"
  }
  ```
- **Responses:**
  - `200 OK` (`AuthenticatedUserResource`): Returns `id`, `fullName`, `email`, `role`, `phoneNumber`, `status`, `emailVerified`, and signed `token` (JWT HS256).
  - `401 Unauthorized`: `InvalidCredentials`.
  - `403 Forbidden`: `EmailNotVerified` or `UserInactive`.

### 4. Sign Out — `POST /api/v1/authentication/sign-out`
- **Auth:** Required (`[Authorize]`)
- **Responses:**
  - `204 No Content`: Sign-out event recorded for the authenticated user.
  - `401 Unauthorized`: Missing/invalid Bearer token.

## User Profile Endpoints (`/api/v1/users`)

### 5. Get User by ID — `GET /api/v1/users/{id}`
- **Auth:** Required (`[Authorize]`)
- **Responses:** `200 OK` (`UserResource`), `401 Unauthorized`, `404 Not Found` (`UserNotFound`).

### 6. Update User Profile — `PATCH /api/v1/users/{id}`
- **Auth:** Required (`[Authorize]`) — allowed for the account owner (`sub == id`) or an `Admin`.
- **Request Body (`UpdateUserResource`):**
  ```json
  {
    "fullName": "Lucia Torres M.",
    "phoneNumber": "+51 999888777"
  }
  ```
- **Responses:** `200 OK` (`UserResource`), `400 Bad Request`, `401 Unauthorized`, `403 Forbidden` (`ForbiddenProfileAccess`), `404 Not Found`.

## Brevo Configuration (Production)

```text
Brevo__Enabled=true
BREVO_API_KEY=<xkeysib-...>
Brevo__SenderEmail=<verified-sender>
Brevo__FrontendBaseUrl=https://agridron-frontend.onrender.com
JWT_SECRET=<min-32-chars-secret>
```

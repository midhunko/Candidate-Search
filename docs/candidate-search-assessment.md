# Machine Test: Candidate Search Engineering Assessment

## Overview

This assessment builds a small candidate search feature end to end: registration and login with JWT auth, a filterable/sortable/paginated candidate search API, and a React + TypeScript UI that consumes it.

| Component      | Stack / Requirement                |
| :------------- | :--------------------------------- |
| Backend        | ASP.NET Core Web API               |
| Frontend       | React + TypeScript                 |
| Database       | PostgreSQL                         |
| Authentication | JWT                                |
| ORM            | EF Core or Dapper — either is fine |

**Expected duration:** 24 hours.

**Evaluation focus:** Correct and secure authentication, database-level querying (not in-memory filtering in C#), clean and composable API design, a working React UI with proper loading/error/auth states, and code organized well enough for someone else to pick up.

**Scope note on schema:** The candidate profile fields referenced throughout this brief (`age` or date of birth, `gender`, `location`, `education`, `created_at`, `last_login_at`, etc.) are intentionally given without a schema — designing the underlying table(s) and migrations is part of what is being assessed.

---

## Task 1 — User Registration & Login

### Register

`POST /api/auth/register`

```json
{
  "email": "user@example.com",
  "password": "Password@123"
}
```

**Requirements:**
- Email must be unique — return `409 Conflict` (or `400` with a clear message) if it's already taken.
- Password must never be stored as plain text — hash it (BCrypt, Argon2, or PBKDF2 via ASP.NET Core Identity or a library of your choice).
- Validate required fields and password strength; return `400` with a structured validation-error body rather than a bare `500`.

### Login

`POST /api/auth/login`

```json
{
  "email": "user@example.com",
  "password": "Password@123"
}
```

**On success, return a JWT:**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "expiresIn": 3600
}
```

**Failure & tracking:**
- On failure, return `401 Unauthorized` without revealing whether the email or the password was the wrong part.
- Update `last_login_at` on every successful login.

---

## Task 2 — JWT Authentication

Every candidate-facing endpoint must be protected. A request with no token, an expired token, or a malformed one gets `401 Unauthorized` — never a `500` or a silently empty result.

```text
Authorization: Bearer <jwt-token>
```

**Set up:**
- JWT bearer authentication in `Program.cs` (issuer, audience, signing key, clock skew).
- Token validation and expiration — `expiresIn` from Task 1 should match the token's actual `exp` claim.
- `[Authorize]` on every candidate controller/endpoint.
- Current-logged-in-candidate identification from JWT claims (e.g., a `sub` / `NameIdentifier` claim carrying the candidate's `id`) — used by Task 3 to exclude the caller from their own search results.

---

## Task 3 — Candidate Search

`GET /api/candidates/search`

`GET /api/candidates/search?page=1&pageSize=20`

Returns a page of candidate profiles. The logged-in candidate must never appear in their own search results — exclude their `id` (read from the JWT claims) in the query itself, not by filtering the result set afterward in C#.

---

## Task 4 — Search Filters

All filters below are optional query-string parameters, applied only when supplied:

- **Age:** `GET /api/candidates/search?minAge=25&maxAge=32`
- **Gender:** `GET /api/candidates/search?gender=Female`
- **Location:** `GET /api/candidates/search?location=Kochi`

---

## Task 5 — Education Multi-Select Search

`education` must accept multiple comma-separated values and match candidates whose education is *any* of them:

`GET /api/candidates/search?education=BTech,MTech,MBA`

Given UI checkbox options (`B.Tech`, `M.Tech`, `MBA`, `MCA`, `PhD`), the expected SQL behavior is:

```sql
WHERE education IN ('B.Tech', 'M.Tech', 'MBA')
```

> **Implementation note:** How the incoming comma-separated string is parsed and represented (split in controller, custom model binder, or value object) is flexible, as long as the resulting query is a single `IN` (or EF Core `Contains`-over-a-list equivalent) evaluated in PostgreSQL — not `N` separate queries or an in-memory filter. Also ensure consistent normalization/mapping if query values like `BTech` differ from stored display values like `B.Tech` (or align UI checkbox values and DB values and document the convention).

---

## Task 6 & 7 — Created Date & Last Login Date Filters

### Created Date

Add `createdFrom` / `createdTo`:

`GET /api/candidates/search?createdFrom=2026-09-01&createdTo=2026-09-22`

Returns candidates whose profile was created within that range (inclusive).

### Last Login Date

Add a `last_login_at` column to the candidate table, and support `lastLoginFrom` / `lastLoginTo`:

`GET /api/candidates/search?lastLoginFrom=2026-09-01&lastLoginTo=2026-09-22`

Candidates who have never logged in should simply not match a `lastLoginFrom` / `lastLoginTo` filter — decide and document how `null` `last_login_at` is treated.

---

## Task 9 — Pagination

*(Note: Brief numbering jumps from Task 6 & 7 to Task 9.)*

Support `page` and `pageSize`:

`?page=2&pageSize=20`

**Response shape:**

```json
{
  "page": 2,
  "pageSize": 20,
  "totalCount": 135,
  "items": [
    {
      "id": 101,
      "name": "Anjali",
      "age": 28,
      "education": "M.Tech",
      "location": "Kochi",
      "createdAt": "2026-09-10",
      "lastLoginAt": "2026-09-21"
    }
  ]
}
```

**Critical requirement:** Do not load all candidates into memory and filter/paginate in C#. Filtering, counting, and pagination (`Skip` / `Take` in EF Core, or `LIMIT` / `OFFSET` in raw SQL) must happen at the PostgreSQL level against a query with all filters already applied.

---

## Task 10 — Sorting

Support sorting by at least:
- `createdAt`
- `lastLoginAt`
- `age`

Example: `?sortBy=lastLoginAt&sortOrder=desc`

Default when `sortBy` / `sortOrder` are omitted: `createdAt DESC`. Sorting, like filtering, must be applied in the database query, not after materializing results in C#.

---

## Task 11 — React + TypeScript Screens

### Login
- Email field
- Password field
- `Login` button
- On successful login, store the JWT (local storage or session storage) and route to Candidate Search.

### Candidate Search
- **Age range** (two number inputs or a slider): `[ 25 ] - [ 32 ]`
- **Gender:** dropdown
- **Location:** text input
- **Education:** checkboxes, multi-select (`B.Tech`, `M.Tech`, `MBA`, `MCA`, `PhD`, ...)
- **Created Date:** From / To date pickers
- **Last Login:** From / To date pickers
- **`Search` and `Reset` buttons**
- **Results list/table:** `name`, `age`, `education`, `location` (and anything else worth surfacing) with pagination controls.

---

## Task 12 — React API Handling

Every protected request must send the JWT:

```text
Authorization: Bearer <token>
```

Handle explicitly:
- **Loading:** A visible loading state while a search request is in flight.
- **API errors:** A non-2xx or network failure surfaces a readable message, not a blank screen or an unhandled promise rejection.
- **401 Unauthorized:** Clear the stored token and redirect to the login screen.
- **Empty results:** An explicit "no candidates match your filters" state, not a blank table.
- **Pagination:** Next/previous (or page-number) controls wired to `page` / `pageSize`, disabled appropriately at the first/last page.

---

## Submission Guidelines

Submit a Git repository (link or zip) containing:
- Backend and frontend source, in separate folders/projects.
- A `README.md` with:
  - Setup steps (PostgreSQL connection string, how to run migrations, any seed data)
  - How to run the backend and frontend locally
  - Any assumptions made where the brief was ambiguous
- Configuration via `appsettings.json` / `.env` — no hardcoded secrets or connection strings in source.
- A short note on how long was spent, and what to do next with more time.
- Commit incrementally rather than submitting one giant commit.

---

## Bonus Points (Optional)

- Unit or integration tests around the search query building.
- Swagger/OpenAPI documentation for the API.
- A `docker-compose.yml` that brings up the API and PostgreSQL together.
- Refresh tokens alongside the access token.
- Debounced search-as-you-type on the frontend, and syncing filter state to the URL's query string.

# Candidate Search Engineering Assessment

Full-stack Candidate Search application built with **ASP.NET Core 8 Web API** (Clean Architecture + EF Core + PostgreSQL) and **React + TypeScript + Redux Toolkit / RTK Query + Material UI**.

## Quick Start (After `git clone`)

### Option 1: Guided One-Command Setup (Recommended)

1. **Run the bootstrap script** (creates local config files with a random JWT key and restores .NET + npm dependencies):
   - **Windows (PowerShell):**
     ```powershell
     .\setup.ps1
     ```
   - **macOS / Linux:**
     ```bash
     chmod +x setup.sh && ./setup.sh
     ```
2. **Start PostgreSQL 16:**
   ```bash
   docker compose up -d
   ```
   *(Or use a local PostgreSQL 16 instance on `localhost:5432` and create database `candidate_search`.)*
3. **Run Backend & Frontend (two terminals):**
   ```bash
   # Terminal 1 — auto-applies EF Core migrations and seeds 35 candidates in Development
   cd backend && dotnet run --project src/Presentation/CandidateSearch.API
   ```
   ```bash
   # Terminal 2
   cd frontend && npm run dev
   ```
4. Open **http://localhost:5173** and sign in with `tester@example.com` / `Password@123` (or `demo@example.com` / `Password@123`).

### Option 2: Docker Compose Full-Stack (PostgreSQL + API)

```bash
docker compose --profile fullstack up -d --build
cd frontend && npm ci && npm run dev
```

---

## Project Structure

```text
candidate-search/
├── backend/                     # ASP.NET Core 8 Web API (Clean Architecture)
│   ├── src/
│   │   ├── Domain/              # Candidate entity & standard option constants
│   │   ├── Application/         # MediatR CQRS commands/queries, FluentValidation, DTOs
│   │   ├── Infrastructure/      # BCrypt password hashing, JWT token generation, current user
│   │   ├── Persistence/         # ApplicationDbContext, EF Core configurations, migrations, seeder
│   │   └── Presentation/
│   │       └── CandidateSearch.API/
│   └── tests/
│       ├── CandidateSearch.UnitTests/
│       └── CandidateSearch.IntegrationTests/
├── frontend/                    # React + TypeScript + Vite + RTK Query + Material UI
├── docker-compose.yml           # Optional PostgreSQL 16 container setup
├── .env.example
└── README.md
```

---

## Prerequisites

- **.NET 8 SDK** (`8.0+`)
- **Node.js** (`20+`) and `npm`
- **PostgreSQL 16** (local native PostgreSQL or Docker via `docker-compose.yml`)

---

## Configuration (No Hardcoded Secrets)

Committed `backend/src/Presentation/CandidateSearch.API/appsettings.json` contains empty placeholders for secrets and connection strings.

### 1. Backend Configuration

Copy `backend/src/Presentation/CandidateSearch.API/appsettings.Development.json.example` to `appsettings.Development.json` (already gitignored, or run `.\setup.ps1` / `./setup.sh` to generate it automatically):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=candidate_search;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "Issuer": "CandidateSearch.API",
    "Audience": "CandidateSearch.Client",
    "SigningKey": "replace-with-a-32-plus-character-secret-signing-key",
    "ExpiresInSeconds": 3600
  },
  "SeedData": {
    "Enabled": true
  }
}
```

### 2. Frontend Configuration

Copy `frontend/.env.example` to `frontend/.env`:

```env
VITE_API_BASE_URL=http://localhost:5151
```

---

## Database Setup, Migrations & Seed Data

### Option A: Local PostgreSQL 16

Ensure PostgreSQL 16 is running on `localhost:5432` and create the `candidate_search` database:

```bash
createdb -h localhost -p 5432 -U postgres candidate_search
```

### Option B: Docker Compose (Optional)

```bash
docker compose up -d
```

### Apply EF Core Migrations

From `backend/`:

```bash
dotnet tool restore # or: dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update --project src/Persistence --startup-project src/Presentation/CandidateSearch.API
```

### Seed Data

When `"SeedData:Enabled": true` in `appsettings.Development.json`, starting the API in `Development` automatically migrates and seeds **35 deterministic candidate profiles** if the `candidates` table is empty.

- **Primary QA / Test account (ID `1`):**
  - Email: `tester@example.com`
  - Password: `Password@123`
- **Secondary Demo account:**
  - Email: `demo@example.com`
  - Password: `Password@123`
- All seeded accounts share the password `Password@123` and include boundary ages (`24`, `25`, `32`, `33`), boundary `created_at` timestamps (`2026-09-01` and `2026-09-22 23:59:59 UTC`), three explicit `NULL` `last_login_at` records, and mixed degrees (`B.Tech`, `M.Tech`, `MBA`, `MCA`, `PhD`) across `Kochi`, `Bengaluru`, `Chennai`, `Mumbai`, `Hyderabad`, and `Pune`.

---

## Running Locally

### 1. Start the Backend API

```bash
cd backend
dotnet run --project src/Presentation/CandidateSearch.API
```

- API base URL: `http://localhost:5151`
- Swagger UI (with Bearer JWT auth support): `http://localhost:5151/swagger`

### 2. Run Backend Tests

`dotnet test` executes both the **unit test suite** (11 tests) and the **PostgreSQL `WebApplicationFactory` integration suite** (10 tests — auto-creates `candidate_search_test` on `localhost:5432` if missing; override via `CANDIDATE_SEARCH_TEST_CONNECTION`):

```bash
cd backend
dotnet test
```

### 3. Start the Frontend App

```bash
cd frontend
npm install
npm run dev
```

- Frontend URL: `http://localhost:5173`

---

## Architectural & Ambiguity Assumptions

1. **Optional Profile Fields on Registration (`POST /api/auth/register`):**
   - The brief's register example sends only `{ "email", "password" }`, while candidates also have `name`, `date_of_birth`, `gender`, `location`, and `education`.
   - `POST /api/auth/register` accepts optional profile fields (`name`, `age`, `dateOfBirth`, `gender`, `location`, `education`) and defaults `name` to the email prefix when omitted so both minimal `{ email, password }` requests and full UI registrations succeed.
2. **Storing `date_of_birth` Instead of Static `age`:**
   - The `candidates` table stores `date_of_birth` (`date`, nullable) so candidate ages do not become stale over time.
   - `minAge` and `maxAge` filters translate to SARGable `date_of_birth` range comparisons in PostgreSQL (`date_of_birth <= today - minAge years` and `date_of_birth > today - (maxAge + 1) years`) so PostgreSQL indexes remain usable.
3. **Education Multi-Select Normalization (`Task 5`):**
   - The brief shows both `?education=BTech,MTech,MBA` (no dots) and `'B.Tech'`, `'M.Tech'` (with dots).
   - `EducationNormalizer` normalizes both variants (case-insensitively) and supports both comma-separated (`?education=BTech,MBA`) and repeated query parameters (`?education=BTech&education=MBA`).
   - Filtering uses `educations.Contains(c.Education)` inside the EF Core `IQueryable`, compiling to a single PostgreSQL `= ANY (@educations)` / `IN (...)` query.
4. **Inclusive Date Range Upper Bounds & `NULL` `last_login_at` (`Tasks 6 & 7`):**
   - `createdTo` and `lastLoginTo` use an exclusive next-day UTC boundary (`< toDate.AddDays(1) 00:00:00Z`) so profiles created or logged in at any time on the end date are included.
   - Candidates who have never logged in (`last_login_at IS NULL`) are explicitly excluded whenever `lastLoginFrom` or `lastLoginTo` is supplied (`c.LastLoginAt != null && ...`).
5. **Location & Gender Matching (`Task 4`):**
   - `location` uses a case-insensitive substring match (`LOWER(location)` containment in SQL) for better search UX; `gender` uses a case-insensitive exact match.
6. **Database-Level Execution (`Tasks 3, 9, 10`):**
   - Self-exclusion (`c.Id != currentCandidateId`), all optional filters, sorting (`createdAt DESC` default, `lastLoginAt`, `age`, with `.ThenBy(c => c.Id)` tie-breaker), `CountAsync()`, and `Skip`/`Take` execute entirely in PostgreSQL on a single composed `IQueryable<Candidate>`.
7. **Brief Task Numbering:**
   - The assessment brief jumps from Task 6 & 7 directly to Task 9 (there is no Task 8).

---

## Time Spent & Next Steps

- **Time spent:** ~4.5 hours end-to-end (local environment setup, Clean Architecture backend, PostgreSQL migrations & edge-case seeding, unit + `WebApplicationFactory` PostgreSQL integration tests, React + TypeScript + RTK Query + MUI frontend, code review fixes, and browser QA).
- **What I would do next with more time:**
  - Add refresh-token rotation backed by a `refresh_tokens` table alongside short-lived JWT access tokens.
  - Add Testcontainers for ephemeral PostgreSQL containers in CI pipelines.
  - Add a "My Profile" edit screen (`PUT /api/candidates/me`) so newly registered minimal accounts can complete their profile after signing in.
  - Containerize the API in `Dockerfile` and wire it into `docker-compose.yml` for single-command full-stack startup.

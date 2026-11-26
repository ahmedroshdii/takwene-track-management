# Track Management

A Track Management API for a MENA content-distribution company. It manages artists and their tracks, and distributes tracks to DSPs (Digital Service Providers) such as Spotify, Apple Music and YouTube.

- **Backend:** ASP.NET Core Web API (.NET 10), EF Core 10 with SQLite, Clean Architecture, JWT auth
- **Frontend:** Angular (in progress, will live in `frontend/`)

Design decisions and how AI was used are documented in [DECISIONS.md](DECISIONS.md).

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (check with `dotnet --version`)

Nothing else is needed: SQLite is embedded and the EF Core CLI is pinned as a local tool in this repo.

## Run the API

```bash
cd backend
dotnet tool restore                                  # installs the pinned dotnet-ef (10.0.15)
dotnet run --project src/TrackManagement.Api
```

- The API listens on **http://localhost:5182**.
- In Development, pending migrations are applied **automatically on startup**: the database file `trackmanagement.db` is created in `backend/src/TrackManagement.Api/` with the seed data.
- Interactive API docs (Scalar): **http://localhost:5182/scalar/v1**
- OpenAPI document: http://localhost:5182/openapi/v1.json

## Database & migrations

The schema and seed data are both defined in EF Core migrations (`backend/src/TrackManagement.Infrastructure/Persistence/Migrations`).

Run these from the `backend/` folder:

```bash
# Apply migrations manually (creates/updates trackmanagement.db)
dotnet ef database update --project src/TrackManagement.Infrastructure --startup-project src/TrackManagement.Api

# Add a new migration after changing the model
dotnet ef migrations add <Name> --project src/TrackManagement.Infrastructure --startup-project src/TrackManagement.Api --output-dir Persistence/Migrations

# Reset the database: stop the API, delete the file, run again
rm src/TrackManagement.Api/trackmanagement.db*
```

### Seed data

| | |
|---|---|
| DSPs | Spotify, Apple Music, YouTube |
| Artists | 4 fictional artists from Lebanon, Egypt, Saudi Arabia and Morocco |
| Tracks | 10 tracks across Arabic Pop, Indie, Mahraganat, Shaabi, Hip-Hop, Khaleeji and Rai, covering all three statuses |
| Distributions | 17 entries covering pending, live and rejected |

## Authentication (JWT)

Read endpoints are public. **Every endpoint that changes data requires a JWT** (`POST /api/artists`, `POST /api/tracks`, `POST /api/tracks/{id}/distribute`, `PATCH /api/tracks/{id}/status`).

### 1. Get a token

Development demo credentials (from `appsettings.Development.json`):

| Username | Password |
|---|---|
| `admin` | `Takwene@2026` |

**bash / curl**

```bash
curl -X POST http://localhost:5182/api/auth/token \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Takwene@2026"}'
```

**PowerShell**

```powershell
$token = (Invoke-RestMethod -Method Post -Uri http://localhost:5182/api/auth/token `
  -ContentType "application/json" `
  -Body '{"username":"admin","password":"Takwene@2026"}').accessToken
```

Response:

```json
{ "accessToken": "eyJhbGciOi...", "tokenType": "Bearer", "expiresAt": "2026-11-26T12:00:00Z" }
```

Tokens expire after 60 minutes. The token endpoint is rate-limited to **5 requests per minute per IP** (HTTP 429 after that).

### 2. Use the token

```bash
curl -X PATCH http://localhost:5182/api/tracks/3/status \
  -H "Authorization: Bearer <accessToken>" \
  -H "Content-Type: application/json" \
  -d '{"status":"submitted"}'
```

In Scalar (`/scalar/v1`), paste the token into the **Bearer** authentication field.

## Endpoints

| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/token` | — | Exchange demo credentials for a JWT |
| GET | `/api/artists` | — | List all artists |
| POST | `/api/artists` | JWT | Create an artist |
| GET | `/api/tracks?artistId=&genre=&status=` | — | List tracks (all filters optional, genre is case-insensitive) |
| GET | `/api/tracks/{id}` | — | Track details including its DSP distributions |
| POST | `/api/tracks` | JWT | Create a track for an artist (always starts as `draft`) |
| POST | `/api/tracks/{id}/distribute` | JWT | Submit a track to one or more DSPs |
| PATCH | `/api/tracks/{id}/status` | JWT | Update a track's status |

### Example bodies

```jsonc
// POST /api/artists
{ "name": "Layla Haddad", "email": "layla@example.com", "country": "LB" }   // country = ISO 3166-1 alpha-2

// POST /api/tracks
{ "title": "Beirut Nights", "artistId": 1, "isrc": "LB-A1A-26-00009", "releaseDate": "2026-12-01", "genre": "Arabic Pop" }

// POST /api/tracks/{id}/distribute
{ "dspIds": [1, 2] }

// PATCH /api/tracks/{id}/status
{ "status": "submitted" }   // draft | submitted | distributed
```

### Business rules

- **ISRC** must match `CC-XXX-YY-NNNNN` (hyphens optional). It is stored normalized (`LBA1A2600009`) and must be unique.
- **Status transitions:** `draft → submitted`, `submitted → draft`, `submitted → distributed`. `distributed` is final.
- **Distribution:** a DSP that already has a pending or live distribution for the track can't be submitted again. A rejected one can be resubmitted. Distributing a `draft` track moves it to `submitted`. If one DSP in the request fails a check, nothing is saved.

### Error format

All errors are [RFC 9457 ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457). Business errors include a stable `code`:

```json
{
  "title": "Business rule violated",
  "status": 422,
  "detail": "Cannot change track status from 'draft' to 'distributed'.",
  "code": "Track.InvalidStatusTransition",
  "traceId": "00-..."
}
```

| Status | When |
|---|---|
| 400 | Invalid input, or a reference to an artist/DSP that doesn't exist (`errors` holds per-field messages) |
| 401 | Missing/invalid token, or wrong credentials |
| 404 | Track not found |
| 409 | Duplicate ISRC or email, or track already distributed to a DSP |
| 422 | Invalid status transition |
| 429 | Too many token requests |
| 500 | Unexpected error (details are logged, never returned) |

## Configuration

| Setting | Where | Notes |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | `appsettings.json` | `Data Source=trackmanagement.db` |
| `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiryMinutes` | `appsettings.json` | |
| `Jwt:SigningKey` | `appsettings.Development.json` | **Dev only.** At least 32 characters, or the app refuses to start |
| `DemoUser:Username`, `DemoUser:Password` | `appsettings.Development.json` | **Dev only** |
| `Cors:AllowedOrigins` | `appsettings.json` | Defaults to `http://localhost:4200` (Angular) |

The dev signing key and demo password are committed on purpose so the project runs immediately after cloning. **Outside Development, supply them through environment variables** (they are not in `appsettings.json`):

```bash
Jwt__SigningKey="<random 32+ char secret>"
DemoUser__Username="..."
DemoUser__Password="..."
```

## Project structure

```
backend/
├── TrackManagement.sln
└── src/
    ├── TrackManagement.Domain/          # Entities, enums, business rules, Result/Error (no dependencies)
    ├── TrackManagement.Application/     # Services, DTOs + validation, repository interfaces
    ├── TrackManagement.Infrastructure/  # EF Core DbContext, configurations, seed data, migrations, repositories
    └── TrackManagement.Api/             # Controllers, JWT auth, error handling, OpenAPI
```

Dependencies point inward: `Api → Application + Infrastructure`, `Infrastructure → Application`, `Application → Domain`.

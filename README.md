# SnapLink

SnapLink is a full-stack URL shortener built with .NET 10 ASP.NET Core, EF Core 10, PostgreSQL/NeonDB, Angular, Tailwind CSS, and Playwright.

## Features

- Base62 short codes and optional custom aliases
- Optional link expiration
- `IMemoryCache` redirect target caching
- Click tracking and analytics via `GET /api/links/{code}/stats`
- QR code modal
- Paginated and ordered link listings
- RFC 7807 `ProblemDetails` error responses
- Partitioned `write-policy` and `redirect-policy` rate limiting
- Configured CORS origins and security headers
- Backend, frontend, and end-to-end automated test suites

## Tech Stack

- Backend: .NET 10 ASP.NET Core Web API, EF Core 10, Npgsql
- Database: PostgreSQL on NeonDB
- Frontend: Angular standalone components, Reactive Forms, Tailwind CSS
- Testing: xUnit, Angular/Vitest, Playwright Chromium

## Project Structure

```text
.
├── src/
│   ├── backend/          # ASP.NET Core API
│   └── frontend/         # Angular application
├── database/
│   └── schema.sql        # PostgreSQL schema
├── tests/
│   └── SnapLink.Tests/   # .NET unit and integration tests
└── docs/                 # Architecture and project documentation
```

## API Reference

| Method | Route | Purpose |
|---|---|---|
| `GET` | `/health` | Health status |
| `POST` | `/api/links` | Create a short link |
| `GET` | `/api/links?page=1&pageSize=20` | Paginated, ordered link list |
| `GET` | `/api/links/{code}/stats` | Link metadata and click analytics |
| `DELETE` | `/api/links/{code}` | Delete a link |
| `GET` | `/{code}` | Resolve and redirect a short code |

Swagger/OpenAPI is available at `/swagger` in Development.

## Local Setup

### Prerequisites

- .NET 10 SDK
- Node.js and npm
- PostgreSQL/NeonDB connection details

### Backend

```powershell
cd src/backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<Npgsql connection string>"

# Apply database/schema.sql to your Neon/PostgreSQL database.
dotnet run --launch-profile http
```

The API uses `http://localhost:5265` with the current launch profile. Swagger is available at `http://localhost:5265/swagger`.

Do not place a real database password or connection string in `appsettings.json`.

### Frontend

```powershell
cd src/frontend
npm install
ng serve
```

The frontend development server runs at `http://localhost:4200`.

## Testing

```powershell
# Backend
dotnet test

# Angular unit tests
cd src/frontend
ng test --watch=false

# Playwright
npx playwright install chromium
npx playwright test
```

## Security

- Database credentials should remain in local .NET user-secrets.
- Production deployments should receive database credentials through environment variables or their secret-management platform.
- Never commit `.env`, `.env.local`, `*.secret`, Neon configuration containing secrets, API keys, or private keys.

## License

MIT. See [LICENSE](LICENSE).

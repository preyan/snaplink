<div align="center">

# SnapLink

**A focused, full-stack URL shortener for fast sharing and click analytics.**

[Features](#features) · [Architecture](#architecture) · [Quick Start](#quick-start) · [API Reference](#api-reference) · [Testing](#quality-and-testing) · [Contributing](#contributing)

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![Angular](https://img.shields.io/badge/Angular-22-DD0031?style=flat-square&logo=angular)](https://angular.dev/)
[![PostgreSQL / NeonDB](https://img.shields.io/badge/PostgreSQL-NeonDB-4169E1?style=flat-square&logo=postgresql)](https://neon.com/)
[![Tailwind CSS](https://img.shields.io/badge/Tailwind-CSS-38B2AC?style=flat-square&logo=tailwindcss)](https://tailwindcss.com/)
[![Playwright E2E](https://img.shields.io/badge/Playwright-E2E-45BA4B?style=flat-square&logo=playwright)](https://playwright.dev/)
[![xUnit](https://img.shields.io/badge/xUnit-Tests-512BD4?style=flat-square)](https://xunit.net/)
[![MIT License](https://img.shields.io/badge/license-MIT-111827?style=flat-square)](LICENSE)
[![Code Style](https://img.shields.io/badge/code%20style-Prettier-F7B93E?style=flat-square&logo=prettier)](https://prettier.io/)
[![Commits](https://img.shields.io/badge/commits-Conventional-111827?style=flat-square)](https://www.conventionalcommits.org/)

<!-- No GitHub remote is configured; uncomment and replace OWNER/REPO once this repository has a remote:
![CI](https://img.shields.io/github/actions/workflow/status/OWNER/REPO/ci.yml?style=flat-square)
-->

</div>

## Features

| Area | Capability |
|---|---|
| Short links | Base62 codes, optional custom aliases, and TTL expiration |
| Redirects | `IMemoryCache` target caching and click-event recording |
| Analytics | Daily 7-day counts, top referrers, recent clicks, and total clicks |
| Frontend | QR modal, copy/delete actions, toasts, and monochrome responsive UI |
| API errors | RFC 7807 `ProblemDetails` for invalid, missing, conflicted, expired, and rate-limited requests |
| Resilience | Partitioned `write-policy` and `redirect-policy` rate limiting |
| Security | Strict CORS configuration, forwarded headers, and security headers |

## Architecture

```mermaid
flowchart LR
    C["Client / Browser"] --> A["Angular UI"]
    A --> API[".NET 10 ASP.NET Core API"]
    API --> CACHE["IMemoryCache"]
    API --> DB["NeonDB PostgreSQL"]
    CACHE --> API
```

<details>
<summary><strong>Project Structure</strong></summary>

```text
.
├── src/
│   ├── backend/                 # .NET 10 ASP.NET Core API
│   │   ├── Controllers/
│   │   ├── DTOs/
│   │   ├── Data/
│   │   ├── Models/
│   │   └── Services/
│   └── frontend/                # Angular standalone application
│       ├── e2e/
│       └── src/app/
├── database/
│   └── schema.sql               # PostgreSQL schema
├── tests/
│   └── SnapLink.Tests/          # xUnit unit and integration tests
├── docs/                        # Architecture and project docs
├── CONTRIBUTING.md
├── SECURITY.md
├── CODE_OF_CONDUCT.md
└── LICENSE
```

</details>

## API Reference

| Method | Endpoint | Rate-limit policy | Description | Success | Common errors |
|---|---|---|---|---|---|
| `GET` | `/health` | Disabled | Backend health status | `200` | `503` |
| `POST` | `/api/links` | `write-policy` | Create a Base62/custom-alias short link | `201` | `400`, `409`, `429` |
| `GET` | `/api/links?page=1&pageSize=20` | None | Paginated, descending-created-at link list | `200` | `429` |
| `GET` | `/api/links/{code}/stats` | None | Metadata and click analytics | `200` | `404` |
| `DELETE` | `/api/links/{code}` | `write-policy` | Delete a link and evict its cache entry | `204` | `404`, `429` |
| `GET` | `/{code}` | `redirect-policy` | Resolve target and redirect | `302` | `404`, `410`, `429` |

Swagger/OpenAPI is available at `/swagger` in Development.

## Quick Start

### Prerequisites

- .NET 10 SDK
- Node.js and npm
- A PostgreSQL/NeonDB database

### Backend

```powershell
cd src/backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<Npgsql connection string>"

# Apply database/schema.sql to the target PostgreSQL/NeonDB database.
dotnet run --launch-profile http
```

Default API URL: `http://localhost:5265`  
Swagger: `http://localhost:5265/swagger`

Keep real credentials out of `appsettings.json`.

### Frontend

```powershell
cd src/frontend
npm install
ng serve
```

Frontend: `http://localhost:4200`

## Deployment & Docker

### Docker Compose

Copy `.env.example` to `.env`, fill the Neon/PostgreSQL connection settings, then start the API:

```powershell
docker compose up --build api
```

NeonDB mode uses `ConnectionStrings__DefaultConnection` from the environment. For the optional self-hosted PostgreSQL profile:

```powershell
docker compose --profile local-db up --build
```

The local database profile mounts `database/schema.sql` at PostgreSQL initialization and uses the `POSTGRES_*` values from `.env.example`.

The API container listens on port `8080` and exposes `/health`.

### Deploy the API container

Render, Fly.io, Railway, Azure Container Apps, or another container platform can build `src/backend/Dockerfile`. Configure:

- `ConnectionStrings__DefaultConnection`
- `Cors__AllowedOrigins`

Set `Cors__AllowedOrigins` to the deployed frontend origin.

### Deploy the frontend to Vercel

Use `src/frontend` as the Vercel root directory. [vercel.json](src/frontend/vercel.json) uses `dist/frontend/browser` and includes SPA rewrites and baseline security headers. Update `src/frontend/src/environments/environment.prod.ts` with the deployed API origin.

## Quality and Testing

| Layer | Command | Scope |
|---|---|---|
| Backend build | `dotnet build` | ASP.NET Core/Npgsql compilation |
| Backend tests | `dotnet test` | xUnit unit and integration tests |
| Angular build | `npm run build` | Angular production bundle |
| Angular tests | `ng test --watch=false` | Vitest/Angular unit specs |
| Browser install | `npx playwright install chromium` | One-time Playwright browser setup |
| End-to-end tests | `npx playwright test` | Chromium critical user journeys |

Run these from `src/backend` for backend commands and `src/frontend` for Angular/Playwright commands, unless stated otherwise.

## Code Quality & Tooling

- `.editorconfig` provides shared UTF-8, line-ending, indentation, C#, TypeScript, HTML, JSON, and Markdown formatting defaults.
- Angular ESLint and Prettier cover frontend linting and formatting.
- Husky runs commit and staged-file checks; commitlint enforces Conventional Commits.
- `dotnet format --verify-no-changes` checks staged backend/test C# formatting.
- Dependabot monitors NuGet, npm, and GitHub Actions dependencies weekly.

Useful frontend commands:

```powershell
cd src/frontend
npm run lint
npm run format
npm run format:check
```

## Security

- Local database credentials belong in .NET user-secrets.
- Production credentials should come from environment variables or a secret-management platform.
- SnapLink applies partitioned rate limiting, strict CORS configuration, forwarded-header handling, and `X-Content-Type-Options`, `X-Frame-Options`, and `Referrer-Policy` response headers.
- Never commit `.env`, `.env.local`, `*.secret`, tokens, private keys, or database passwords.

See [SECURITY.md](SECURITY.md) for responsible reporting.

## Roadmap

- [x] Phases 1–3: backend foundation, links API, and NeonDB setup
- [x] Angular UI and analytics foundation
- [x] Backend, Angular, and Playwright automated QA layers
- [ ] CI/CD workflow
- [ ] Docker/container deployment
- [ ] Vercel/cloud deployment

## Contributing

Contributions are welcome. Read [CONTRIBUTING.md](CONTRIBUTING.md), follow the repository's Conventional Commit convention, and keep secrets out of Git.

## License

Released under the [MIT License](LICENSE).

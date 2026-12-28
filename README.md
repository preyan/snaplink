<div align="center">

# SnapLink

**A fast, full-stack URL shortener with analytics, QR sharing, and container-ready deployment.**

[Features](#features) · [Architecture](#architecture) · [Quick Start](#quick-start) · [API Reference](#api-reference) · [Testing & CI](#testing-and-ci) · [Contributing](#contributing)

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![Angular](https://img.shields.io/badge/Angular-22-DD0031?style=flat-square&logo=angular)](https://angular.dev/)
[![PostgreSQL / NeonDB](https://img.shields.io/badge/PostgreSQL-NeonDB-4169E1?style=flat-square&logo=postgresql)](https://neon.com/)
[![Tailwind CSS](https://img.shields.io/badge/Tailwind-CSS-38B2AC?style=flat-square&logo=tailwindcss)](https://tailwindcss.com/)
[![Docker](https://img.shields.io/badge/Docker-Container-2496ED?style=flat-square&logo=docker)](https://www.docker.com/)
[![Playwright](https://img.shields.io/badge/Playwright-E2E-45BA4B?style=flat-square&logo=playwright)](https://playwright.dev/)
[![xUnit](https://img.shields.io/badge/xUnit-Tests-512BD4?style=flat-square)](https://xunit.net/)
[![MIT License](https://img.shields.io/badge/license-MIT-111827?style=flat-square)](LICENSE)
[![CI](https://github.com/preyan/snaplink/actions/workflows/ci.yml/badge.svg)](https://github.com/preyan/snaplink/actions/workflows/ci.yml)
[![CodeQL](https://github.com/preyan/snaplink/actions/workflows/codeql.yml/badge.svg)](https://github.com/preyan/snaplink/actions/workflows/codeql.yml)
[![Release](https://img.shields.io/github/v/release/preyan/snaplink?style=flat-square)](https://github.com/preyan/snaplink/releases)

</div>

CI is defined in [`.github/workflows/ci.yml`](.github/workflows/ci.yml).

Repository: [preyan/snaplink](https://github.com/preyan/snaplink) · Clone: `git clone https://github.com/preyan/snaplink.git`

## Features

| Area | Implemented capability |
|---|---|
| Short links | Base62 codes, optional custom aliases, and expiration timestamps |
| Redirects | `IMemoryCache` target caching with delete/expiry cache eviction |
| Analytics | Total clicks, seven-day daily counts, top referrers, and recent click events |
| Angular UI | Reactive shortener form, link list, copy/delete actions, toasts, QR modal, and analytics view |
| API errors | RFC 7807 `ProblemDetails` for 400, 404, 409, 410, and 429 responses |
| Resilience | IP-partitioned `write-policy` and `redirect-policy` rate limiting |
| Security | Configured CORS origins, forwarded headers, and baseline security headers |
| Deployment | .NET container, Docker Compose profiles, and Angular Vercel configuration |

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
│   ├── backend/
│   │   ├── Dockerfile
│   │   ├── Controllers/
│   │   ├── DTOs/
│   │   ├── Data/
│   │   ├── Models/
│   │   └── Services/
│   └── frontend/
│       ├── e2e/
│       ├── vercel.json
│       └── src/app/
├── database/
│   └── schema.sql
├── tests/
│   └── SnapLink.Tests/
├── .github/
│   ├── workflows/ci.yml
│   ├── dependabot.yml
│   ├── ISSUE_TEMPLATE/
│   └── PULL_REQUEST_TEMPLATE.md
├── docker-compose.yml
├── .env.example
├── docs/
│   ├── ARCHITECTURE.md
│   ├── PROGRESS.md
│   └── UI_SPEC.md
├── CONTRIBUTING.md
├── SECURITY.md
├── CODE_OF_CONDUCT.md
├── CHANGELOG.md
└── LICENSE
```

</details>

## Screenshots & Usage Guide

### 1. Shorten a URL

Enter `https://example.com`, optionally add a custom alias and expiration, then submit the form.

![SnapLink home and created links list](docs/screenshots/01-home-create.png)

### 2. Share & Generate a QR Code

Copy the shortened link with one click or open **QR** to display and share/download the QR code.

![SnapLink QR code modal](docs/screenshots/02-qr-modal.png)

### 3. Track click analytics

Open **Stats** to load `GET /api/links/{code}/stats` and inspect total clicks, seven-day daily trends, top referrers, and recent clicks.

![SnapLink analytics view](docs/screenshots/03-analytics.png)

### 4. Manage & delete links

Delete a link from the list to remove it and evict its redirect cache entry; future redirects should return `404`.

## API Reference

| Method | Endpoint | Policy | Description | Success | Common errors |
|---|---|---|---|---|---|
| `GET` | `/health` | Disabled | Health status | `200` | `503` |
| `POST` | `/api/links` | `write-policy` | Create a Base62/custom-alias short link | `201` | `400`, `409`, `429` |
| `GET` | `/api/links?page=1&pageSize=20` | None | Paginated, descending-created-at link list | `200` | `429` |
| `GET` | `/api/links/{code}/stats` | None | Metadata and click analytics | `200` | `404` |
| `DELETE` | `/api/links/{code}` | `write-policy` | Delete a link | `204` | `404`, `429` |
| `GET` | `/{code}` | `redirect-policy` | Resolve and redirect | `302` | `404`, `410`, `429` |

Development Swagger/OpenAPI: `/swagger`.

## Quick Start

### Local development

**Backend**

```powershell
cd src/backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<Npgsql NeonDB connection string>"

# Apply database/schema.sql to the target PostgreSQL/NeonDB database.
dotnet run --launch-profile http
```

Default API: `http://localhost:5265`  
Swagger: `http://localhost:5265/swagger`

**Frontend**

```powershell
cd src/frontend
npm install
ng serve
```

Frontend: `http://localhost:4200`

### Docker Compose

Copy `.env.example` to `.env` and replace placeholders. NeonDB mode:

```powershell
docker compose up --build
```

Optional local PostgreSQL profile:

```powershell
docker compose --profile local-db up --build
```

The Compose API listens on `8080`. The local database profile mounts `database/schema.sql` for initialization.

## Deployment

### API container

Build `src/backend/Dockerfile` on Render, Fly.io, Railway, Azure Container Apps, or another container platform. Configure:

- `ConnectionStrings__DefaultConnection`
- `Cors__AllowedOrigins`

Set CORS to the deployed Angular origin.

### Angular on Vercel

Use `src/frontend` as the Vercel root directory. `vercel.json` uses `dist/frontend/browser`, SPA rewrites, and baseline security headers. Update `src/frontend/src/environments/environment.prod.ts` with the deployed API origin.

## Testing and CI

| Layer | Command |
|---|---|
| Backend build | `dotnet build` |
| Backend tests | `dotnet test` |
| Angular build | `npx ng build --configuration production` (or `npm run build`) |
| Angular unit tests | `ng test --watch=false` |
| Playwright install | `npx playwright install chromium` |
| Playwright E2E | `npx playwright test` |

GitHub Actions runs parallel backend, frontend, and Playwright jobs from [`.github/workflows/ci.yml`](.github/workflows/ci.yml).

Repository tooling includes `.editorconfig`, Angular ESLint, Prettier, Husky, `commitlint`, `dotnet format`, lint-staged secret checks, and weekly Dependabot updates.

## Security

Local database credentials belong in .NET user-secrets. Production should use environment variables or a secret-management platform. Never commit `.env`, `.env.local`, `*.secret`, tokens, private keys, or database passwords.

See [SECURITY.md](SECURITY.md) for reporting guidance.

## Roadmap

- [x] Backend foundation and PostgreSQL/NeonDB
- [x] Links API, redirect caching, and analytics
- [x] Angular UI, QR modal, and analytics
- [x] Backend, Angular, and Playwright QA
- [x] GitHub Actions CI
- [x] Container/Docker Compose and Vercel configuration
- [ ] Live cloud deployment

## Contributing

Read [CONTRIBUTING.md](CONTRIBUTING.md), review [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md), follow Conventional Commits, and keep secrets out of Git.

## Releasing

Push a semantic version tag to start the release pipeline:

```powershell
git tag v1.0.0
git push origin v1.0.0
```

The workflow verifies backend/frontend builds and tests, publishes `ghcr.io/preyan/snaplink-api:<tag>` and `latest`, and creates a GitHub Release with the Angular ZIP artifact.

Architecture: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) · Changelog: [CHANGELOG.md](CHANGELOG.md) · License: [LICENSE](LICENSE)

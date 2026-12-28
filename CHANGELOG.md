# Changelog

All notable changes to **SnapLink** will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.0.0] - 2026-12-28

### Added
- Added the release pipeline for verified frontend artifacts, GHCR Docker publishing, and GitHub Releases.
- Added GitHub CodeQL security analysis for C# and JavaScript/TypeScript on pushes, pull requests, and a weekly schedule.
- Added backend container/Docker Compose deployment configuration and Angular Vercel SPA configuration.
- Added GitHub Actions CI configuration for parallel backend, frontend, and Playwright jobs.
- Added repository quality tooling: `.editorconfig`, Angular ESLint, Prettier, Husky, lint-staged, commitlint, `dotnet format`, and Dependabot.
- Added open-source community documentation: README, CONTRIBUTING, SECURITY, CODE_OF_CONDUCT, MIT LICENSE, pull request template, and issue templates.
- Polished the README with upstream links, architecture, screenshots, Docker/Vercel guidance, CI badges, and release instructions.
- Added Impeccable design polish across the Angular home and analytics views.
- Added .NET xUnit unit and integration tests covering encoders, link service behavior, and API endpoints.
- Added Angular unit tests and Playwright Chromium end-to-end coverage.
- Completed QA automation across backend and frontend: 21 xUnit tests, Angular unit tests, and Playwright Chromium E2E coverage; live health/create/list/redirect/stats/delete flow verified.
- Built the SnapLink Angular frontend foundation: standalone routed views, typed API service with RFC 7807 error handling, reactive link form, link management/copy/delete/toasts, QR modal, and analytics with Chart.js.
- Connected SnapLink to the NeonDB production branch using local .NET user-secrets and applied the PostgreSQL schema; verified live health, create, list, redirect, stats, and delete flows end-to-end.
- Implemented Phase 2 backend links API: requested create/list/stats/delete/redirect endpoints, Base62/custom aliases, memory-cache redirects, asynchronous click recording, and analytics DTOs.
- Documented the implemented Phase 1 and Phase 2 backend state, including Npgsql/EF Core foundation, health and Swagger/OpenAPI, API hardening, and main-branch-only Git workflow.
- Added backend hardening: partitioned write and redirect rate-limit policies with RFC 7807 429 responses, health endpoint rate-limit opt-out, strict configured CORS origins, forwarded-header support, security headers, and HTTP(S) URL length validation.
- Added `AddHealthChecks()` and an OpenAPI-visible `GET /health` endpoint backed by `HealthCheckService`, with healthy and RFC 7807 unhealthy responses; verified Swagger UI and OpenAPI at `/swagger` and `/swagger/v1/swagger.json`.
- Added Phase 2 backend API foundation: ProblemDetails and global exception handling, Swagger/OpenAPI UI, health endpoint, link DTOs, cached link service, CRUD/statistics endpoints, and redirect handling.
- Added Phase 1 backend foundation: `ShortLink` and `ClickEvent` models, Base62 encoder, EF Core PostgreSQL `AppDbContext`, and raw PostgreSQL schema DDL.
- Initialized Git repository and project folder structure (`.github`, `.vscode`, `database`, `docs`, `src`, `tests`).
- Scaffolded .NET 10 Web API backend (`src/backend/SnapLink.Api`).
- Scaffolded Angular frontend (`src/frontend`).
- Added `CHANGELOG.md` and `.gitignore`.


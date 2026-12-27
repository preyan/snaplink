# SnapLink — Project Rules

## Stack
- Backend: .NET 10 Web API (`src/backend/SnapLink.Api`), EF Core 10, Npgsql 10 (PostgreSQL / NeonDB)
- Frontend: Angular (`src/frontend`), standalone components, Signals, `@if`/`@for`, strict TypeScript, SCSS
- No Docker locally; frontend deploys to Vercel.

## Architecture & Security
- Keep backend simple: Controllers, Services, DTOs, Models, Data (no MediatR/CQRS).
- Never expose EF Core entity models directly from API endpoints—always use DTOs.
- Validate URLs (`http`/`https` only). Use parameterized queries / EF Core LINQ only.
- Never hardcode secrets or connection strings; use `dotnet user-secrets` locally.

## UI & Docs
- Strictly follow `docs/UI_SPEC.md` (minimal monochrome, `1px` borders, no heavy shadows or gradients).
- Read `docs/ARCHITECTURE.md` and `docs/PROGRESS.md` before major changes.
- After completing a milestone and verifying builds, update `docs/PROGRESS.md` and `CHANGELOG.md` under `## [Unreleased]`.

## Git Hygiene
- Use Conventional Commits (`feat:`, `fix:`, `docs:`, `chore:`, `refactor:`, `test:`).
- Keep commits small, logical, and always leave the build green.
- Work directly on `main` only for this repository; do not create feature branches.

## Workspace Skills
Project skills are maintained under `.github/skills/` (not `.agents/` or `.codex/`). Relevant installed skills include:
- `angular-developer` for Angular implementation and architecture.
- `neon-postgres` for Neon/PostgreSQL connection and platform work.
- `postgres-best-practices` for schema, indexing, migrations, and query guidance.
- `impeccable` for frontend design and UI polish.
- SnapLink-specific skills such as `debug-snaplink`, `ef-migration`, and `snaplink-checkpoint`.

## Added Standards
- **Backend OpenAPI/Swagger:** Enable Swagger UI (`/swagger`) in Development (using `Swashbuckle.AspNetCore` or `Microsoft.AspNetCore.OpenApi` + Swagger UI) with clear XML/endpoint summaries and response status codes.
- **Backend Best Practices:** Add global exception handling returning RFC 7807 `ProblemDetails`, input validation, structured logging via `ILogger`, and a `GET /health` endpoint.
- **Frontend Styling:** Use **Tailwind CSS** (minimal monochrome palette mapped to CSS variables in `styles.scss`, `1px` borders, no heavy shadows or gradients) plus clean accessibility (`aria-label`, keyboard focus states).

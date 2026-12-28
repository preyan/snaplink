# SnapLink — Build Progress

## Current Status
- **Active Phase:** QA complete — Phase 7 — Open-source polish
- **Last Working Build:** Backend and frontend automated suites; live full-stack flow verified
- **Known Ports:** Backend HTTPS: `TBD` | Angular: `http://localhost:4200`

## Checkpoints
- [x] Tooling verified (.NET 10, Node, Git Bash)
- [x] Repo initialized, folders created, `CHANGELOG.md` & `.gitignore` added
- [x] Copilot instructions, `ARCHITECTURE.md`, `UI_SPEC.md`, `PROGRESS.md` added
- [x] Phase 1: `ShortLink`, `ClickEvent`, `Base62Encoder`, `AppDbContext`, `database/schema.sql`, and Npgsql registration
- [x] Phase 2: Links DTOs, `ILinkService`/`LinkService` (`IMemoryCache`), create/list/stats/delete/redirect endpoints, and click analytics
- [x] Health checks, OpenAPI-visible `GET /health`, and Swagger UI at `/swagger` in Development
- [x] Backend hardening: partitioned write/redirect rate-limit policies, strict configured CORS origins, forwarded headers, security headers, and HTTP/HTTPS URL validation (2048-character maximum)
- [x] Phase 3: NeonDB production branch connected through Npgsql user-secrets and `database/schema.sql` applied
- [ ] EF Core `InitialCreate` migration (optional follow-up to the raw schema deployment)
- [x] Phase 4: Angular minimal theme (`styles.scss`), typed `LinkService`, routing, and monochrome Tailwind foundation
- [x] Phase 5: Home view, QR modal (`qrcode`), copy/delete controls, and toast notifications
- [x] Phase 6: Analytics view (KPI cards, Chart.js 7-day bar chart, referrers, recent clicks)
- [ ] Phase 7: Open-source polish (`LICENSE`, `CONTRIBUTING.md`, `README.md`, `vercel.json`)
- [x] Automated QA: backend xUnit unit/integration suite, Angular unit suite, and Playwright Chromium E2E suite
- [x] GitHub Actions CI workflow for backend build/format/tests, frontend lint/format/build/unit tests, and Playwright E2E
- [x] Container and cloud deployment polish (backend Dockerfile, Compose profiles, Vercel SPA configuration)

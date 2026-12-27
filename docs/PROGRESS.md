# SnapLink — Build Progress

## Current Status
- **Active Phase:** Phase 3 — Database Migration & NeonDB
- **Last Working Build:** Backend: Phase 2 links API, caching, and analytics implemented and security hardened; Frontend: Scaffolded
- **Known Ports:** Backend HTTPS: `TBD` | Angular: `http://localhost:4200`

## Checkpoints
- [x] Tooling verified (.NET 10, Node, Git Bash)
- [x] Repo initialized, folders created, `CHANGELOG.md` & `.gitignore` added
- [x] Copilot instructions, `ARCHITECTURE.md`, `UI_SPEC.md`, `PROGRESS.md` added
- [x] Phase 1: `ShortLink`, `ClickEvent`, `Base62Encoder`, `AppDbContext`, `database/schema.sql`, and Npgsql registration
- [x] Phase 2: Links DTOs, `ILinkService`/`LinkService` (`IMemoryCache`), create/list/stats/delete/redirect endpoints, and click analytics
- [x] Health checks, OpenAPI-visible `GET /health`, and Swagger UI at `/swagger` in Development
- [x] Backend hardening: partitioned write/redirect rate-limit policies, strict configured CORS origins, forwarded headers, security headers, and HTTP/HTTPS URL validation (2048-character maximum)
- [ ] Phase 3: NeonDB `user-secrets` + EF Core `InitialCreate` migration
- [ ] Phase 4: Angular minimal theme (`styles.scss`), `LinkService` (Signals), routing
- [ ] Phase 5: Home view, QR modal (`qrcode`), Toast notifications
- [ ] Phase 6: Analytics view (KPI cards + Chart.js 7-day bar chart)
- [ ] Phase 7: Open-source polish (`LICENSE`, `CONTRIBUTING.md`, `README.md`, `vercel.json`)

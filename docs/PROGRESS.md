# SnapLink — Build Progress

## Current Status
- **Active Phase:** Phase 3 — Database Migration & NeonDB
- **Last Working Build:** Backend: Scaffolded | Frontend: Scaffolded
- **Known Ports:** Backend HTTPS: `TBD` | Angular: `http://localhost:4200`

## Checkpoints
- [x] Tooling verified (.NET 10, Node, Git Bash)
- [x] Repo initialized, folders created, `CHANGELOG.md` & `.gitignore` added
- [x] Copilot instructions, `ARCHITECTURE.md`, `UI_SPEC.md`, `PROGRESS.md` added
- [x] Phase 1: Models (`ShortLink`, `ClickEvent`), `Base62Encoder`, `AppDbContext`, `database/schema.sql`
- [x] Phase 2: DTOs, `LinkService` (`IMemoryCache`), `LinksController`, `RedirectController`, CORS
- [x] Health check services and OpenAPI-visible `GET /health` endpoint verified; Swagger UI enabled for Development
- [x] Backend hardening: rate limiting, strict CORS, forwarded headers, security headers, and URL validation
- [ ] Phase 3: NeonDB `user-secrets` + EF Core `InitialCreate` migration
- [ ] Phase 4: Angular minimal theme (`styles.scss`), `LinkService` (Signals), routing
- [ ] Phase 5: Home view, QR modal (`qrcode`), Toast notifications
- [ ] Phase 6: Analytics view (KPI cards + Chart.js 7-day bar chart)
- [ ] Phase 7: Open-source polish (`LICENSE`, `CONTRIBUTING.md`, `README.md`, `vercel.json`)

# SnapLink Architecture

## Stack
- **Backend:** .NET 10 Web API (`src/backend`), EF Core 10 + Npgsql 10 (NeonDB)
- **Frontend:** Angular (`src/frontend`), standalone components, Signals, SCSS
- **Caching:** `IMemoryCache` for hot redirect lookups (`GET /{code}`)

## Database Tables (PostgreSQL)
- `short_links`: `id` (BIGINT identity), `short_code` (VARCHAR(16) unique), `original_url` (TEXT), `custom_alias` (BOOL), `created_at` (TIMESTAMPTZ), `expires_at` (TIMESTAMPTZ?), `click_count` (BIGINT)
- `click_events`: `id` (BIGINT identity), `short_link_id` (FK cascade), `clicked_at` (TIMESTAMPTZ), `referrer` (TEXT?), `user_agent` (TEXT?)

## API Endpoints
- `POST /api/links` — Create short link (Base62 from DB ID or custom alias)
- `GET /api/links` — List links (supports search filter)
- `GET /api/links/{code}/analytics` — Total clicks, 7-day daily counts, top referrers, recent clicks
- `DELETE /api/links/{id}` — Delete link
- `GET /{code}` — Redirect (`302`), `404` if missing, `410` if expired

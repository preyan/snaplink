# SnapLink Architecture

## Stack
- **Backend:** .NET 10 Web API (`src/backend`), EF Core 10 + Npgsql 10 (NeonDB)
- **Frontend:** Angular (`src/frontend`), standalone components, Signals, SCSS
- **Caching:** `IMemoryCache` for hot redirect lookups (`GET /{code}`)
- **API Operations:** Swagger/OpenAPI UI at `/swagger` in Development, `GET /health`, global ProblemDetails exception handling
- **API Hardening:** IP-partitioned rate limiting, configured CORS origins, forwarded headers, and `X-Content-Type-Options`, `X-Frame-Options`, and `Referrer-Policy` security headers

## Database Tables (PostgreSQL)
- `short_links`: `id` (BIGINT identity), `short_code` (VARCHAR(16) unique), `original_url` (TEXT), `custom_alias` (BOOL), `created_at` (TIMESTAMPTZ), `expires_at` (TIMESTAMPTZ?), `click_count` (BIGINT)
- `click_events`: `id` (BIGINT identity), `short_link_id` (FK cascade), `clicked_at` (TIMESTAMPTZ), `referrer` (TEXT?), `user_agent` (TEXT?)

## API Endpoints
- `POST /api/links` — Create short link (Base62 from DB ID or custom alias)
- `GET /api/links` — Paginated, ordered list of links (pagination via `page`/`pageSize`; no search filter currently)
- `GET /api/links/{code}/stats` — Link metadata, 7-day daily counts, top referrers, and recent clicks
- `DELETE /api/links/{code}` — Delete link
- `GET /{code}` — Redirect (`302`), `404` if missing, `410` if expired
- `GET /health` — Health status (`200`) or RFC 7807 `503` ProblemDetails

## Backend Controls
- `POST` and `DELETE` `/api/links` requests use the `write-policy` partitioned sliding-window limiter (20 requests/minute per IP, no queue).
- Redirect requests (`GET /{code}`) use the `redirect-policy` partitioned fixed-window limiter (120 requests/minute per IP, no queue).
- `/health` is excluded from rate limiting.
- CORS allows origins configured by `AllowedOrigins`; the default is `http://localhost:4200`.
- Long URLs must use `http` or `https` and must be no longer than 2048 characters.

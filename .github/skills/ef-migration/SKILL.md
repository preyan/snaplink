---
name: ef-migration
description: Create or apply EF Core 10 PostgreSQL migrations for SnapLink using Npgsql 10. Use when modifying ShortLink, ClickEvent, or AppDbContext.
---
# EF Core 10 Migration
1. Confirm `Npgsql.EntityFrameworkCore.PostgreSQL` and `Microsoft.EntityFrameworkCore.Design` in `src/backend/SnapLink.Api.csproj` remain on `10.*` (not `11.*`).
2. Run `dotnet ef migrations add <MigrationName>` from `src/backend`.
3. Verify the generated migration uses snake_case table/column names (`short_links`, `click_events`) and required indexes.
4. Never hardcode connection strings; rely on `dotnet user-secrets`.

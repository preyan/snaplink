# Contributing to SnapLink

Thanks for helping improve SnapLink.

## Local setup

1. Install .NET 10, Node.js/npm, and access to a PostgreSQL/NeonDB database.
2. Configure the backend:

   ```powershell
   cd src/backend
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<Npgsql connection string>"
   dotnet run --launch-profile http
   ```

3. Configure and run the frontend:

   ```powershell
   cd src/frontend
   npm install
   ng serve
   ```

Apply `database/schema.sql` to the target PostgreSQL database before exercising database-backed endpoints.

## Before opening a pull request

- Keep changes focused and follow existing architecture and UI conventions.
- Do not commit secrets, `.env`, `.env.local`, `*.secret`, credentials, or private keys.
- Update relevant documentation and changelog entries.
- Run:

  ```powershell
  dotnet build
  dotnet test
  ```

  ```powershell
  cd src/frontend
  npm run build
  ng test --watch=false
  npx playwright test
  ```

Frontend lint/format checks are also available:

```powershell
cd src/frontend
npm run lint
npm run format:check
```

Repository hooks run Prettier/Angular ESLint for staged frontend files, `dotnet format --verify-no-changes` for backend/test C#, and lightweight secret checks. Keep `.editorconfig` formatting and Conventional Commit subjects consistent.

## Conventional Commits

Use a concise Conventional Commit subject:

- `feat: add ...`
- `fix: correct ...`
- `docs: update ...`
- `chore: ...`
- `test: ...`
- `refactor: ...`
- `style: ...`

Scoped forms such as `feat(frontend): ...` are also appropriate.
